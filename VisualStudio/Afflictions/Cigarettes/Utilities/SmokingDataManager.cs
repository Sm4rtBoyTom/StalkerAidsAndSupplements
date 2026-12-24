using System.Collections;
using AfflictionComponent.Components;
using ModData;
using Newtonsoft.Json;
using Il2CppTLD.Gameplay.Condition;

namespace StalkerAidsAndSupplementsMod.Afflictions
{
    // Entry point called by the cigarette-smoking patch.
    internal class SmokingAfflictionUtils
    {
        internal static void TrackCigaretteUsage()
        {
            SmokingDataManager.Instance?.OnCigaretteSmoked();
        }
    }

    internal class SmokingDataManager
    {
        internal static SmokingDataManager Instance { get; private set; }

        private readonly ModDataManager dataManager = new ModDataManager("StalkerAidsAndSupplements", false);

        private const string ShownKey = "NaturalBandageShown";

        internal bool WasShown() => dataManager.Load(ShownKey) == "true";
        internal void MarkShown() => dataManager.Save("true", ShownKey);

        // =====================================================================
        // Configuration
        // =====================================================================

        private const float TIME_WINDOW = 1080f;

        private const int MINOR_LUNG_THRESHOLD = 90;
        private const int RISK_CIGARETTES_TO_ADDICTION = 20;

        private const float ADDICTION_ROLL_HOURS = 24f;
        private const float ADDICTION_DELAY_HOURS = 24f;
        private const float INSOMNIA_CHECK_HOURS = 48f;
        private const float RISK_DECAY_HOURS = 24f;

        private const float SMOKE_COUGH_CHANCE = 33f;
        private const float SEVERE_COUGH_CHANCE = 18f;
        private const float MINOR_COUGH_CHANCE = 9f;
        private const float INSOMNIA_CHANCE = 25f;

        private const float LUNG_DAMAGE_CHANCE_PER_CIGARETTE = 2f;
        private const float LUNG_DAMAGE_CHANCE_MAX = 25f;

        private const float ADDICTION_CHANCE_PER_CIGARETTE = 2f;
        private const float ADDICTION_CHANCE_MAX = 35f;

        private const float NEVER = -1f;

        // =====================================================================
        // Saved data
        // =====================================================================

        internal class SmokingData
        {
            // Cigarette counters.
            public int RecentCigarettes;
            public int LifetimeCigarettes;
            public int CigarettesWhileAtRisk;
            public int CigarettesWhileAddicted;
            public float LastCigaretteTime;

            // Addiction state.
            public bool AddictionPending;
            public float FirstCigaretteTime;

            // Scheduled events, measured in hours played (not paused).
            // NEVER (-1) means that the event is not scheduled.
            public float AddictionRollAt = NEVER;
            public float RiskDecayAt = NEVER;
            public float StartAddictionAt = NEVER;
            public float InsomniaCheckAt = NEVER;
        }

        private static SmokingData Data = new SmokingData();

        // Read-only accessors used by other affliction classes.
        internal static int Cigarettes_Recent => Data.RecentCigarettes;
        internal static int Cigarettes_LifeTime => Data.LifetimeCigarettes;
        internal static float Cigarette_Time_Last => Data.LastCigaretteTime;
        internal static int Cigarettes_Risk_Active => Data.CigarettesWhileAtRisk;
        internal static int Cigarettes_Addiction_Active => Data.CigarettesWhileAddicted;
        internal static float First_Cigarette_Time => Data.FirstCigaretteTime;

        private int lastHour = -1;

        // =====================================================================
        // Initialization and time helpers
        // =====================================================================

        internal SmokingDataManager() { Instance = this; }

        private static float Now
        {
            get
            {
                TimeOfDay tod = GameManager.GetTimeOfDayComponent();
                return tod != null ? tod.GetHoursPlayedNotPaused() : 0f;
            }
        }

        private static bool IsDue(float deadline, float now)
        {
            return deadline >= 0f && now >= deadline;
        }

        // =====================================================================
        // Main update
        // =====================================================================

        internal void Update()
        {
            string scene = GameManager.m_ActiveScene;

            if (scene == "MainMenu" || scene == "Boot" || scene == "Empty")
                return;

            TimeOfDay tod = GameManager.GetTimeOfDayComponent();
            if (tod == null)
                return;

            AfflictionManager manager = AfflictionManager.GetAfflictionManagerInstance();
            if (manager == null)
                return;

            float now = tod.GetHoursPlayedNotPaused();

            UpdateSchedule(manager, now);
            UpdateHourly(manager, tod);
        }

        // =====================================================================
        // Scheduled events
        // =====================================================================

        private void UpdateSchedule(AfflictionManager manager, float now)
        {
            bool changed = false;

            // -----------------------------------------------------------------
            // Addiction risk decay
            // Every 24 hours without smoking, risk decreases by 5%.
            // -----------------------------------------------------------------

            if (IsDue(Data.RiskDecayAt, now))
            {
                Data.RiskDecayAt = NEVER;
                changed = true;

                if (manager.HasAfflictionOfType(typeof(AddictionRisk)) && Data.CigarettesWhileAtRisk > 0)
                {
                    Data.CigarettesWhileAtRisk--;

                    if (Data.CigarettesWhileAtRisk <= 0)
                    {
                        CureFirst<AddictionRisk>(manager);
                    }
                    else
                    {
                        Data.RiskDecayAt = now + RISK_DECAY_HOURS;
                    }
                }
            }

            // -----------------------------------------------------------------
            // Daily addiction chance
            // The chance increases with each cigarette smoked while at risk.
            // -----------------------------------------------------------------

            if (IsDue(Data.AddictionRollAt, now))
            {
                Data.AddictionRollAt = NEVER;
                changed = true;

                if (manager.HasAfflictionOfType(typeof(AddictionRisk)))
                {
                    float chance = Mathf.Clamp(Data.CigarettesWhileAtRisk * ADDICTION_CHANCE_PER_CIGARETTE, 0f, ADDICTION_CHANCE_MAX);

                    if (UnityEngine.Random.Range(0f, 100f) < chance)
                    {
                        BeginAddiction(manager, now);
                    }
                    else
                    {
                        Data.AddictionRollAt = now + ADDICTION_ROLL_HOURS;
                    }
                }
            }

            // -----------------------------------------------------------------
            // Delayed addiction onset
            // Addiction is applied 24 hours after the successful roll.
            // -----------------------------------------------------------------

            if (IsDue(Data.StartAddictionAt, now))
            {
                Data.StartAddictionAt = NEVER;
                changed = true;

                if (Data.AddictionPending)
                {
                    NicotineAddiction addiction = new NicotineAddiction();
                    addiction.Start();

                    Data.AddictionPending = false;
                }
            }

            // -----------------------------------------------------------------
            // Insomnia checks
            // While addicted, check for insomnia every 48 hours.
            // -----------------------------------------------------------------

            if (IsDue(Data.InsomniaCheckAt, now))
            {
                Data.InsomniaCheckAt = NEVER;
                changed = true;

                if (manager.HasAfflictionOfType(typeof(NicotineAddiction)))
                {
                    InsomniaManager insomnia = GameManager.GetInsomniaComponent();

                    if (insomnia != null && !insomnia.HasInsomniaAffliction())
                    {
                        if (UnityEngine.Random.Range(0f, 100f) < INSOMNIA_CHANCE)
                        {
                            insomnia.ApplyInsomniaAffliction(InsomniaCause.ElectrostaticFog);
                        }
                        Data.InsomniaCheckAt = now + INSOMNIA_CHECK_HOURS;
                    }
                }
            }
            if (changed) Save();
        }

        // Called when an affliction is created to initialize its timers.
        internal void ScheduleEvents(string afflictionType)
        {
            float now = Now;

            switch (afflictionType)
            {
                case "AddictionRisk":

                    if (Data.AddictionRollAt < 0f) Data.AddictionRollAt = now + ADDICTION_ROLL_HOURS;
                    if (Data.RiskDecayAt < 0f) Data.RiskDecayAt = now + RISK_DECAY_HOURS;
                    break;

                case "NicotineAddiction":

                    if (Data.InsomniaCheckAt < 0f) Data.InsomniaCheckAt = now + INSOMNIA_CHECK_HOURS;
                    break;
            }
        }

        // =====================================================================
        // Hourly events
        // =====================================================================

        private void UpdateHourly(AfflictionManager manager, TimeOfDay tod)
        {
            int hour = Mathf.FloorToInt(tod.GetHour());

            if (hour == lastHour) return;

            bool firstSample = lastHour < 0;
            lastHour = hour;

            if (firstSample) return;

            // Severe lung damage causes more frequent coughing.
            if (manager.HasAfflictionOfType(typeof(LungDamage)))
            {
                if (UnityEngine.Random.Range(0f, 100f) < SEVERE_COUGH_CHANCE) TriggerCough();
            }
            // Minor lung damage causes less frequent coughing.
            if (manager.HasAfflictionOfType(typeof(MinorLungDamage)))
            {
                if (UnityEngine.Random.Range(0f, 100f) < MINOR_COUGH_CHANCE) TriggerCough();
            }
        }

        // =====================================================================
        // Smoking logic
        // =====================================================================

        internal void OnCigaretteSmoked()
        {
            // Chance to cough whenever a cigarette is smoked.
            if (UnityEngine.Random.Range(0f, 100f) < SMOKE_COUGH_CHANCE) TriggerCough();

            float now = Now;

            // Reset the recent-cigarette window if enough time has passed.
            if (now - Data.LastCigaretteTime > TIME_WINDOW)
            {
                Data.RecentCigarettes = 0;
                Data.FirstCigaretteTime = now;
            }

            if (Data.RecentCigarettes == 0)
                Data.FirstCigaretteTime = now;

            Data.RecentCigarettes++;
            Data.LifetimeCigarettes++;
            Data.LastCigaretteTime = now;

            AfflictionManager manager = AfflictionManager.GetAfflictionManagerInstance();
            if (manager == null)
            {
                Save();
                return;
            }

            // -----------------------------------------------------------------
            // Already addicted
            // Smoking resets the 14-day addiction duration.
            // -----------------------------------------------------------------

            if (manager.HasAfflictionOfType(typeof(NicotineAddiction)))
            {
                Data.CigarettesWhileAddicted++;

                CheckLungDamage(manager);
                CheckMinorLungDamage(manager);

                manager.GetAfflictionsOfType(typeof(NicotineAddiction)).FirstOrDefault()?.ResetAffliction(false);

                Save();
                return;
            }

            // -----------------------------------------------------------------
            // Addiction risk is active
            // Smoking increases risk and postpones its next decay.
            // -----------------------------------------------------------------

            if (manager.HasAfflictionOfType(typeof(AddictionRisk)))
            {
                Data.CigarettesWhileAtRisk++;
                Data.RiskDecayAt = now + RISK_DECAY_HOURS;

                CheckMinorLungDamage(manager);

                if (Data.CigarettesWhileAtRisk >= RISK_CIGARETTES_TO_ADDICTION)
                {
                    BeginAddiction(manager, now);
                }

                Save();
                return;
            }

            // -----------------------------------------------------------------
            // No addiction risk yet
            // Check whether the player's smoking frequency is high enough.
            // -----------------------------------------------------------------

            float daysElapsed = (now - Data.FirstCigaretteTime) / 24f;

            float cigarettesPerDay =
                Data.RecentCigarettes / Mathf.Max(daysElapsed, 1f);

            if (cigarettesPerDay >= 6f
                || (cigarettesPerDay >= 4f && Data.RecentCigarettes >= 16)
                || (cigarettesPerDay >= 3f && Data.RecentCigarettes >= 24))
            {
                TriggerAddictionRisk(now);
            }

            CheckMinorLungDamage(manager);
            Save();
        }

        // =====================================================================
        // Addiction logic
        // =====================================================================

        // Starts addiction risk after the player's smoking frequency reaches
        // the required threshold.
        private void TriggerAddictionRisk(float now)
        {
            Data.CigarettesWhileAtRisk = 1;
            Data.RiskDecayAt = now + RISK_DECAY_HOURS;

            AddictionRisk newRisk = new AddictionRisk();
            newRisk.Start();

            // Start a fresh recent-cigarette tracking period.
            Data.RecentCigarettes = 0;
            Data.FirstCigaretteTime = 0f;
        }

        // Removes addiction risk and schedules nicotine addiction after a delay.
        private void BeginAddiction(AfflictionManager manager, float now)
        {
            CureFirst<AddictionRisk>(manager, silent: true);

            Data.AddictionPending = true;
            Data.StartAddictionAt = now + ADDICTION_DELAY_HOURS;
        }

        // =====================================================================
        // Lung damage
        // =====================================================================

        private void CheckLungDamage(AfflictionManager manager)
        {
            if (manager.HasAfflictionOfType(typeof(LungDamage)))
                return;

            float chance = Mathf.Clamp(
                Data.CigarettesWhileAddicted * LUNG_DAMAGE_CHANCE_PER_CIGARETTE,
                0f,
                LUNG_DAMAGE_CHANCE_MAX);

            if (UnityEngine.Random.Range(0f, 100f) < chance)
            {
                LungDamage damage = new LungDamage();
                damage.Start();
            }
        }

        private void CheckMinorLungDamage(AfflictionManager manager)
        {
            if (Data.LifetimeCigarettes >= MINOR_LUNG_THRESHOLD
                && !manager.HasAfflictionOfType(typeof(MinorLungDamage))
                && !manager.HasAfflictionOfType(typeof(LungDamage)))
            {
                MinorLungDamage damage = new MinorLungDamage();
                damage.Start();
            }
        }

        // =====================================================================
        // Affliction callbacks
        // =====================================================================

        internal void OnAddictionRiskCured()
        {
            Data.CigarettesWhileAtRisk = 0;
            Data.RiskDecayAt = NEVER;
            Data.AddictionRollAt = NEVER;

            Save();
        }

        internal void OnNicotineAddictionCured()
        {
            Data.CigarettesWhileAddicted = 0;
            Data.InsomniaCheckAt = NEVER;

            Save();
        }

        // =====================================================================
        // Persistence
        // =====================================================================

        internal void Save()
        {
            dataManager.Save(JsonConvert.SerializeObject(Data));
        }

        internal void Load()
        {
            lastHour = -1;

            string? json = dataManager.Load();

            SmokingData? data = string.IsNullOrEmpty(json)
                ? null
                : JsonConvert.DeserializeObject<SmokingData>(json);

            Data = data ?? new SmokingData();
        }

        internal void Reset()
        {
            Data = new SmokingData();
            lastHour = -1;
        }

        // =====================================================================
        // General helpers
        // =====================================================================

        private static void CureFirst<T>(AfflictionManager manager, bool silent = false) where T : CustomAffliction
        {
            CustomAffliction affliction = manager.GetAfflictionsOfType(typeof(T)).FirstOrDefault() as T;
            if (affliction == null) return;

            if (silent) affliction.Cure(false);
            else affliction.Cure();
        }

        private static void TriggerCough()
        {
            PlayerCough cough = GameManager.GetPlayerCough();

            if (cough == null || !cough.IsActive())
                return;

            cough.MaybeStart("Play_SuffocationCough");

            MelonCoroutines.Start(StopCoughAfterDelay(3f));
        }

        private static IEnumerator StopCoughAfterDelay(float seconds)
        {
            yield return new WaitForSeconds(seconds);

            PlayerCough cough = GameManager.GetPlayerCough();

            if (cough != null && cough.IsActive())
                cough.Stop();
        }
    }

    // =====================================================================
    // Save / load hooks
    // =====================================================================

    [HarmonyPatch(typeof(SaveGameSlots), nameof(SaveGameSlots.WriteSlotToDisk),
        new Type[] { typeof(SlotData), typeof(SaveGameSlots.Timestamp) })]
    internal static class SmokingData_SavePatch
    {
        private static void Prefix()
        {
            SmokingDataManager.Instance?.Save();
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadSaveGameSlot),
        new Type[] { typeof(string), typeof(int) })]
    internal static class SmokingData_LoadPatch
    {
        private static void Postfix()
        {
            SmokingDataManager.Instance?.Load();
        }
    }

    [HarmonyPatch(typeof(SaveGameSlots), nameof(SaveGameSlots.CreateSlot),
        new Type[] { typeof(string), typeof(SaveSlotType), typeof(uint), typeof(Episode) })]
    internal static class SmokingData_NewGamePatch
    {
        private static void Postfix()
        {
            SmokingDataManager.Instance?.Reset();
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.DoExitToMainMenu))]
    internal static class SmokingData_ExitToMainMenuPatch
    {
        private static void Postfix()
        {
            SmokingDataManager.Instance?.Reset();
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadMainMenu))]
    internal static class SmokingData_LoadMainMenuPatch
    {
        private static void Postfix()
        {
            SmokingDataManager.Instance?.Reset();
        }
    }
}