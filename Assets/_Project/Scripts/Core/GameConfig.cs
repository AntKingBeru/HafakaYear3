using System;
using Hafaka.MiniGame;
using Hafaka.Shifts;
using Hafaka.Storage;
using UnityEngine;

namespace Hafaka.Core
{
    [DefaultExecutionOrder(-101)]
    [DisallowMultipleComponent]
    public class GameConfig : MonoBehaviour
    {
        // NOTE: Singleton instance, assigned in Awake. Read config through the static accessors below.
        public static GameConfig Instance { get; private set; }

        [Header("Player")]
        [SerializeField] private PlayerMovementConfig movement = new();
        [SerializeField] private PlayerLookConfig look = new();
        [SerializeField] private InteractionConfig interaction = new ();
        [SerializeField] private HighlightConfig highlight = new();
        
        [Header("Game Flow")]
        [SerializeField] private ClockConfig clock = new();
        [SerializeField] private ShiftConfig shifts = new();
        [SerializeField] private CustomerConfig customers = new();
        [SerializeField] private EconomyConfig economy = new();
        [SerializeField] private InspectorConfig inspector = new();
        
        [Header("Kiosk")]
        [SerializeField] private StorageConfig storage = new();
        
        [Header("Mini-Game")]
        [SerializeField] private MiniGameConfig miniGame = new();
        
        [Header("Debug")]
        [SerializeField] private DebugConfig debugOptions = new();
        
        // NOTE: Static accessors – usage: GameConfig.Movement.MoveSpeed
        public static PlayerMovementConfig Movement => Current.movement;
        public static PlayerLookConfig Look => Current.look;
        public static InteractionConfig Interaction => Current.interaction;
        public static HighlightConfig Highlight => Current.highlight;
        public static ClockConfig Clock => Current.clock;
        public static ShiftConfig Shifts => Current.shifts;
        public static CustomerConfig Customers => Current.customers;
        public static EconomyConfig Economy => Current.economy;
        public static InspectorConfig Inspector => Current.inspector;
        public static StorageConfig Storage => Current.storage;
        public static MiniGameConfig MiniGame => Current.miniGame;
        public static DebugConfig DebugOptions => Current.debugOptions;

        private static GameConfig Current
        {
            get
            {
                if (!Instance)
                    Debug.LogError("[GameConfig] No GameConfig in the scene. Add it to the Systems object.");
                return Instance;
            }
        }

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Debug.LogWarning("[GameConfig] Duplicate GameConfig found – removing it.", this);
                Destroy(this);
                return;
            }

            Instance = this;
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
        
        // NOTE: Which color a TintHighlight uses from HighlightConfig.
        public enum HighlightStyle
        {
            Pickup,
            PlacementSpot
        }

        [Serializable]
        public class PlayerMovementConfig
        {
            [field: SerializeField, Tooltip("Walk speed in m/s.")]
            public float MoveSpeed { get; private set; } = 4f;

            [field: SerializeField, Range(-50f, 0f), Tooltip("Gravity acceleration (negative).")]
            public float Gravity { get; private set; } = -20f;
            
            [field: SerializeField, Range(-10f, 0f), Tooltip("Downward velocity kept while grounded so isGrounded stays stable on slopes/steps.")]
            public float GroundedStickVelocity { get; private set; } = -2f;
        }

        [Serializable]
        public class PlayerLookConfig
        {
            [field: SerializeField, Range(0.01f, 1f), Tooltip("Degrees of rotation per pixel of mouse movement.")]
            public float Sensitivity { get; private set; } = 0.1f;

            [field: SerializeField]
            public bool InvertY { get; private set; }

            [field: SerializeField, Range(-89f, 0f)]
            public float MinPitch { get; private set; } = -85f;

            [field: SerializeField, Range(0f, 89f)]
            public float MaxPitch { get; private set; } = 85f;
        }
        
        [Serializable]
        public class InteractionConfig
        {
            [field: SerializeField, Range(0.5f, 10f), Tooltip("How far the player can reach, in metres.")]
            public float Range { get; private set; } = 2.5f;

            [field: SerializeField, Tooltip("Layers the interaction ray can hit (interactables AND walls that should block it).")]
            public LayerMask InteractionMask { get; private set; } = Physics.DefaultRaycastLayers;
        }
        
        [Serializable]
        public class HighlightConfig
        {
            [field: SerializeField, Tooltip("Shader colour property. URP Lit/Unlit: _BaseColor. Built-in: _Color.")]
            public string ColorPropertyName { get; private set; } = "_BaseColor";

            [field: SerializeField]
            public Color PickupColor { get; private set; } = new(1f, 0.85f, 0.2f);

            [field: SerializeField]
            public Color PlacementSpotColor { get; private set; } = new(0.2f, 0.9f, 1f);

            [field: SerializeField, Range(0f, 1f), Tooltip("How strongly the highlight colour replaces the original.")]
            public float Strength { get; private set; } = 0.6f;

            [field: SerializeField, Range(0f, 20f), Tooltip("Pulse speed. 0 = static tint.")]
            public float PulseSpeed { get; private set; } = 4f;

            public Color GetColor(HighlightStyle style) =>
                style == HighlightStyle.PlacementSpot ? PlacementSpotColor : PickupColor;
        }

        [Serializable]
        public class ClockConfig
        {
            [field: SerializeField, Min(0.01f), Tooltip("In-game minutes per real second (1 = one in-game minute per second).")]
            public float MinutesPerRealSecond { get; private set; } = 1f;
        }

        [Serializable]
        public class ShiftConfig
        {
            [field: SerializeField, Range(1, 23),
                    Tooltip("Customer hours start: the first customer arrives at this hour.")]
            public int OpenHour { get; private set; } = 7;

            [field: SerializeField, Range(1, 23),
                    Tooltip("Customer hours end: nobody arrives at or after this hour.")]
            public int CloseHour { get; private set; } = 14;

            [field: SerializeField, Range(0, 180), Tooltip("In-game minutes of getting ready before opening (no customers).")]
            public int PrepMinutes { get; private set; } = 60;

            [field: SerializeField, Range(0, 240), Tooltip("In-game minutes after closing before the business day ends and the summary shows.")]
            public int AfterHoursMinutes { get; private set; } = 60;

            [field: SerializeField, Min(0f), Tooltip("Shortest gap (in-game minutes) between a customer leaving and the next arriving.")]
            public float MinCustomerGapMinutes { get; private set; } = 2f;

            [field: SerializeField, Min(0f), Tooltip("Longest gap (in-game minutes) between a customer leaving and the next arriving.")]
            public float MaxCustomerGapMinutes { get; private set; } = 4f;
            
            public Vector2 GetWindowMinutes(DayPhase phase)
            {
                float open = OpenHour * 60f;
                float close = Mathf.Max(OpenHour + 1, CloseHour) * 60f;
                return phase switch
                {
                    DayPhase.Prep => new Vector2(Mathf.Max(0f, open - PrepMinutes), open),
                    DayPhase.CustomerHours => new Vector2(open, close),
                    DayPhase.AfterHours => new Vector2(close, close + AfterHoursMinutes),
                    _ => Vector2.zero
                };
            }

            public float GetRandomCustomerGap() =>
                UnityEngine.Random.Range(Mathf.Min(MinCustomerGapMinutes, MaxCustomerGapMinutes),
                                         Mathf.Max(MinCustomerGapMinutes, MaxCustomerGapMinutes));
        }

        [Serializable]
        public class CustomerConfig
        {
            [field: SerializeField, Range(0f, 1f), Tooltip("Share of customers who want banned items (0.5 = two equal groups).")]
            public float BannedCustomerShare { get; private set; } = 0.5f;

            [field: SerializeField, Min(2), Tooltip("Customers are dealt from a shuffled bag this size, so the split is exact per bag.")]
            public int IntentBagSize { get; private set; } = 10;

            [field: SerializeField, Range(0f, 1f), Tooltip("Of the banned-item customers, the share that are snitches.")]
            public float SnitchShareOfBanned { get; private set; } = 0.5f;

            [field: SerializeField, Range(0f, 1f), Tooltip("Chance a snitch uses an OLD code word (otherwise they use none).")]
            public float SnitchUsesOldWordChance { get; private set; } = 0.5f;

            [field: SerializeField, Range(1, 5)] public int MinWantedItems { get; private set; } = 1;
            [field: SerializeField, Range(1, 5)] public int MaxWantedItems { get; private set; } = 1;
        }
        
        [Serializable]
        public class EconomyConfig
        {
            [field: SerializeField, Min(0)] public int StartingMoney { get; private set; } = 100;
            [field: SerializeField, Min(0f)] public float RegularSaleMultiplier { get; private set; } = 1.5f;
            [field: SerializeField, Min(0f)] public float BannedSaleMultiplier { get; private set; } = 3f;
            
            public int GetSaleValue(int cost, bool isBanned) =>
                Mathf.RoundToInt(cost * (isBanned ? BannedSaleMultiplier : RegularSaleMultiplier));
        }
        
        [Serializable]
        public class InspectorConfig
        {
            [field: SerializeField, Tooltip("Work days with a scheduled inspector (after the day shift). Empty = every FallbackIntervalDays.")]
            public int[] ScheduledDays { get; private set; } = Array.Empty<int>();

            [field: SerializeField, Min(0), Tooltip("Used when ScheduledDays is empty. 0 = no scheduled inspectors.")]
            public int FallbackIntervalDays { get; private set; } = 3;

            [field: SerializeField, Min(0), Tooltip("0-based day-shift visitor slot the inspector may replace from (2 = 3rd customer).")]
            public int EarliestDayShiftSlot { get; private set; } = 2;

            public bool IsScheduledDay(int day)
            {
                if (ScheduledDays is { Length: > 0 })
                    return Array.IndexOf(ScheduledDays, day) >= 0;
                return FallbackIntervalDays > 0 && day % FallbackIntervalDays == 0;
            }
        }
        
        [Serializable]
        public class StorageConfig
        {
            [field: SerializeField, Min(1), Tooltip("How many items a fake-wall hiding spot holds.")]
            public int FakeWallCapacity { get; private set; } = 3;

            [field: SerializeField, Min(1), Tooltip("How many items a trapdoor hiding spot holds.")]
            public int TrapdoorCapacity { get; private set; } = 4;

            [field: SerializeField, Min(1), Tooltip("How many items an under-the-counter hiding spot holds.")]
            public int UnderCounterCapacity { get; private set; } = 2;

            [field: SerializeField, Min(1), Tooltip("How many items the backroom delivery shelf holds. The supplier won't sell more than fits.")]
            public int BackroomCapacity { get; private set; } = 20;

            [field: SerializeField, Min(0.01f), Tooltip("Seconds a door / panel / trapdoor takes to open or close.")]
            public float CoverAnimationSeconds { get; private set; } = 0.35f;

            // NOTE: Display shelves and the register always hold exactly one item.
            public int GetCapacity(SpotKind kind) => kind switch
            {
                SpotKind.FakeWall => FakeWallCapacity,
                SpotKind.Trapdoor => TrapdoorCapacity,
                SpotKind.UnderCounter => UnderCounterCapacity,
                SpotKind.Backroom => BackroomCapacity,
                _ => 1
            };
        }
        
        [Serializable]
        public class MiniGameConfig
        {
            [field: SerializeField, Min(1f), Tooltip("Real seconds the player gets to solve as many patterns as possible.")]
            public float DurationSeconds { get; private set; } = 15f;

            [field: SerializeField, Min(1), Tooltip("Patterns solved to unlock level 1 info.")]
            public int Level1Score { get; private set; } = 2;

            [field: SerializeField, Min(1), Tooltip("Patterns solved to unlock level 2 info. Treated as at least the level 1 score.")]
            public int Level2Score { get; private set; } = 4;

            // NOTE: Thresholds entered in the wrong order still work – level 2 never comes before level 1.
            public RevealTier GetTier(int score)
            {
                int level2 = Mathf.Max(Level1Score, Level2Score);
                if (score >= level2)
                    return RevealTier.Level2;
                return score >= Level1Score ? RevealTier.Level1 : RevealTier.None;
            }
        }
        
        [Serializable]
        public class DebugConfig
        {
            [field: SerializeField, Tooltip("Phase 1 only: inspections finish by themselves (the real event comes later).")]
            public bool AutoCompleteInspection { get; private set; } = true;

            [field: SerializeField] public bool LogFlowEvents { get; private set; } = true;
        }
    }
}