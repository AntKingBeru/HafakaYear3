// Central, globally accessible configuration for every system. Runs before everything else (execution order -101).
using System;
using System.Collections.Generic;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Storage;
using Hafaka.MiniGame;
using UnityEngine;
using UnityEngine.Serialization;

namespace Hafaka.Core
{
    [DefaultExecutionOrder(-101)]
    [DisallowMultipleComponent]
    public class GameConfig : MonoBehaviour
    {
        // NOTE: Singleton instance, assigned in Awake. Read config through the static accessors below.
        public static GameConfig Instance { get; private set; }

        [Header("Player")]
        [SerializeField] private PlayerLookConfig look = new();
        [SerializeField] private InteractionConfig interaction = new();
        [SerializeField] private HighlightConfig highlight = new();

        [Header("Game Flow")]
        [SerializeField] private ClockConfig clock = new();
        [SerializeField] private ShiftConfig shifts = new();
        [SerializeField] private CustomerConfig customers = new();
        [SerializeField] private EconomyConfig economy = new();

        [Header("Reviews & Suspicion")]
        [SerializeField] private ReviewConfig reviews = new();
        [SerializeField] private SuspicionConfig suspicion = new();

        [Header("Kiosk")]
        [SerializeField] private StorageConfig storage = new();

        [Header("Mini-Game (Hacking)")]
        [SerializeField] private MiniGameConfig miniGame = new();
        
        [Header("PC & Newspaper")]
        [SerializeField] private PcConfig pc = new();
        [SerializeField] private NewspaperConfig newspaper = new();

        [Header("Debug")]
        [SerializeField] private DebugConfig debugOptions = new();

        // NOTE: Static accessors – usage: GameConfig.Reviews.PatienceSeconds
        public static PlayerLookConfig Look => Current.look;
        public static InteractionConfig Interaction => Current.interaction;
        public static HighlightConfig Highlight => Current.highlight;
        public static ClockConfig Clock => Current.clock;
        public static ShiftConfig Shifts => Current.shifts;
        public static CustomerConfig Customers => Current.customers;
        public static EconomyConfig Economy => Current.economy;
        public static ReviewConfig Reviews => Current.reviews;
        public static SuspicionConfig Suspicion => Current.suspicion;
        public static StorageConfig Storage => Current.storage;
        public static MiniGameConfig MiniGame => Current.miniGame;
        public static PcConfig PC => Current.pc;
        public static NewspaperConfig Newspaper => Current.newspaper;
        public static DebugConfig DebugOptions => Current.debugOptions;

        // NOTE: Edit-time access for Scene-view helpers (PlayerSeat's reach sphere) – the static accessors need Play Mode.
        public InteractionConfig InteractionSettings => interaction;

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
    }

    // NOTE: Which color a TintHighlight uses from HighlightConfig.
    public enum HighlightStyle { Pickup, PlacementSpot }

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
        [field: SerializeField, Range(0.5f, 10f), Tooltip("How far the player can reach from the seat, in metres (measured from the camera).")]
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
        [field: SerializeField, Tooltip("Off = shifts run in real time, also while the conversation window or the PC is open. " +
                                        "On = the shift clock stops while any screen is open.")]
        public bool FreezeWhileScreensOpen { get; private set; }
    }
    
    // NOTE: One shift. Everything that differs between shifts lives here – add a list entry to add a shift.
    [Serializable]
    public class ShiftDay
    {
        [field: SerializeField, Min(0f), Tooltip("Real seconds to get ready before customers come. 0 = open right away.")]
        public float PrepSeconds { get; private set; } = 60f;

        [field: SerializeField, Min(1f), Tooltip("Real seconds customers keep coming.")]
        public float OpenSeconds { get; private set; } = 180f;

        [field: SerializeField, Min(0), Tooltip("Rent due when this shift ends.")]
        public int Rent { get; private set; } = 50;

        [field: SerializeField, Tooltip("Free items waiting on the delivery spot when this shift starts. Add an item twice to get two.")]
        public List<ItemDefinition> PresetItems { get; private set; } = new();

        [field: SerializeField, Tooltip("The one item that becomes banned this morning (ignored on shift 1). Empty = none.")]
        public ItemDefinition NewlyBannedItem { get; private set; }

        [field: SerializeField, Tooltip("The one banned item that becomes legal this morning (ignored on shift 1). Empty = none.")]
        public ItemDefinition NewlyUnbannedItem { get; private set; }

        public ShiftDay() { }

        public ShiftDay(float prepSeconds, float openSeconds, int rent)
        {
            PrepSeconds = prepSeconds;
            OpenSeconds = openSeconds;
            Rent = rent;
        }

        public bool HasPrep => PrepSeconds > 0f;
        public float TotalSeconds => PrepSeconds + OpenSeconds;
    }

    [Serializable]
    public class ShiftConfig
    {
        [field: SerializeField, Tooltip("Every shift in order. The first is shift 1; after the last one the game is won.")]
        public List<ShiftDay> Days { get; private set; } = new()
        {
            new ShiftDay(0f, 180f, 50),
            new ShiftDay(60f, 180f, 50)
        };

        [field: SerializeField, FormerlySerializedAs("<MinCustomerGapMinutes>k__BackingField"), Min(0f),
                Tooltip("Shortest gap (real seconds) between a customer leaving and the next arriving.")]
        public float MinCustomerGapSeconds { get; private set; } = 2f;

        [field: SerializeField, FormerlySerializedAs("<MaxCustomerGapMinutes>k__BackingField"), Min(0f),
                Tooltip("Longest gap (real seconds) between a customer leaving and the next arriving.")]
        public float MaxCustomerGapSeconds { get; private set; } = 4f;

        private static readonly ShiftDay Fallback = new(); // NOTE: Only used if the list is empty.

        public bool HasDay(int day) => Days != null && day >= 1 && day <= Days.Count;

        // NOTE: 'day' starts at 1. Out of range = the nearest shift, so nothing breaks before day 1 or after the last.
        public ShiftDay GetDay(int day) =>
            Days == null || Days.Count == 0 ? Fallback : Days[Mathf.Clamp(day, 1, Days.Count) - 1];

        // NOTE: A phase's clock window in seconds since the shift began (x = start, y = end). Other phases return (0, 0).
        public Vector2 GetWindow(int day, DayPhase phase)
        {
            var shift = GetDay(day);
            return phase switch
            {
                DayPhase.Prep => new Vector2(0f, shift.PrepSeconds),
                DayPhase.CustomerHours => new Vector2(shift.PrepSeconds, shift.TotalSeconds),
                _ => Vector2.zero
            };
        }

        // NOTE: True if the item was handed out for free on this day or an earlier one.
        public bool WasPreset(ItemDefinition item, int day)
        {
            for (var i = 1; i <= day && HasDay(i); i++)
                if (GetDay(i).PresetItems.Contains(item))
                    return true;
            return false;
        }

        public float GetRandomCustomerGap() =>
            UnityEngine.Random.Range(Mathf.Min(MinCustomerGapSeconds, MaxCustomerGapSeconds),
                                     Mathf.Max(MinCustomerGapSeconds, MaxCustomerGapSeconds));
    }

    [Serializable]
    public class CustomerConfig
    {
        [field: SerializeField, Range(0f, 1f), Tooltip("Chance a Snitch customer says an OLD code word (otherwise none).")]
        public float SnitchUsesOldWordChance { get; private set; } = 0.5f;

        [field: SerializeField, Range(1, 5), Tooltip("Customers without their own wanted items: fewest random items they ask for.")]
        public int MinWantedItems { get; private set; } = 1;

        [field: SerializeField, Range(1, 5), Tooltip("Customers without their own wanted items: most random items they ask for.")]
        public int MaxWantedItems { get; private set; } = 1;
    }

    [Serializable]
    public class EconomyConfig
    {
        [field: SerializeField, Min(0)] public int StartingMoney { get; private set; } = 100;
        [field: SerializeField, Min(0f)] public float RegularSaleMultiplier { get; private set; } = 1.5f;
        [field: SerializeField, Min(0f)] public float BannedSaleMultiplier { get; private set; } = 3f;

        // NOTE: Rounded to whole money units.
        public int GetSaleValue(int cost, bool isBanned) =>
            Mathf.RoundToInt(cost * (isBanned ? BannedSaleMultiplier : RegularSaleMultiplier));
    }

    // NOTE: Review points – negative = good for the player, positive = suspicious. See ReviewScoring for how they combine.
    [Serializable]
    public class ReviewConfig
    {
        [field: SerializeField, Min(1f), Tooltip("Real seconds a customer waits before leaving. Paused while hacking and in the pause menu.")]
        public float PatienceSeconds { get; private set; } = 45f;

        [field: SerializeField, Min(0f), Tooltip("Delivering in under this many real seconds counts as fast service.")]
        public float FastServiceSeconds { get; private set; } = 20f;

        [field: SerializeField, Tooltip("Everything they wanted was sold. Reversed for snitches.")]
        public int DeliveredPoints { get; private set; } = -15;

        [field: SerializeField, Tooltip("Left without their item (sent away, timed out, failed hack). Reversed for snitches.")]
        public int NotDeliveredPoints { get; private set; } = 15;

        [field: SerializeField, Tooltip("Delivered faster than Fast Service Seconds.")]
        public int FastServicePoints { get; private set; } = -5;

        [field: SerializeField, Tooltip("Delivered, but not fast.")]
        public int SlowServicePoints { get; private set; } = 5;

        [field: SerializeField, Tooltip("Patience ran out – added on top of the not-delivered points.")]
        public int TimeoutPoints { get; private set; } = 10;

        [field: SerializeField, Tooltip("A hacking level was failed – added on top of the not-delivered points.")]
        public int HackFailPoints { get; private set; } = 5;

        [field: SerializeField, Tooltip("Delivering to a snitch – replaces the fast / slow service points.")]
        public int SnitchServicePoints { get; private set; } = 5;

        // NOTE: Strictly under the threshold, and never longer than the customer's patience.
        public bool IsFastService(float waitSeconds) => waitSeconds < Mathf.Min(FastServiceSeconds, PatienceSeconds);
    }

    [Serializable]
    public class SuspicionConfig
    {
        [field: SerializeField, Min(1), Tooltip("A full meter – the inspector arrives and the game is over.")]
        public int MaxPoints { get; private set; } = 100;

        [field: SerializeField, Min(0), Tooltip("Suspicion at the start of the game.")]
        public int StartPoints { get; private set; } = 50;

        [field: SerializeField, Min(1), Tooltip("The HUD meter is divided into sections of this many points.")]
        public int SectionPoints { get; private set; } = 20;

        // NOTE: Never starts full – that would end the game on the first frame.
        public int ClampedStart => Mathf.Clamp(StartPoints, 0, MaxPoints - 1);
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
        [field: SerializeField, Min(1f), Tooltip("Real seconds the player gets for EACH hacking level.")]
        public float DurationSeconds { get; private set; } = 15f;

        [field: SerializeField, FormerlySerializedAs("<Level1Score>k__BackingField"), Min(1),
                Tooltip("Patterns to solve in time to pass level 1.")]
        public int Level1Patterns { get; private set; } = 2;

        [field: SerializeField, FormerlySerializedAs("<Level2Score>k__BackingField"), Min(1),
                Tooltip("Patterns to solve in time to pass level 2 (counted in that level alone).")]
        public int Level2Patterns { get; private set; } = 4;

        public int GetRequiredPatterns(RevealTier level) => level == RevealTier.Level2 ? Level2Patterns : Level1Patterns;
    }

    [Serializable]
    public class PcConfig
    {
        [field: SerializeField, Min(0.01f), Tooltip("Seconds the camera takes to move to the PC and back.")]
        public float CameraMoveSeconds { get; private set; } = 0.35f;
    }

    // NOTE: {item} is replaced with the item's name.
    [Serializable]
    public class NewspaperConfig
    {
        [field: SerializeField] public string PaperTitle { get; private set; } = "The Daily Kiosk";
        [field: SerializeField] public string ArticleTitle { get; private set; } = "Changes to the banned items list";
        [field: SerializeField, TextArea] public string BannedLine { get; private set; } = "Starting today, {item} is banned.";
        [field: SerializeField, TextArea] public string UnbannedLine { get; private set; } = "{item} is no longer banned.";
        [field: SerializeField, TextArea] public string NoChangesLine { get; private set; } = "No changes to the list today.";
    }

    [Serializable]
    public class DebugConfig
    {
        [field: SerializeField] public bool LogFlowEvents { get; private set; } = true;

        [field: SerializeField, Min(0.1f), Tooltip("Longest real time day 1 waits for the UI panels to load before starting anyway.")]
        public float StartupTimeoutSeconds { get; private set; } = 3f;
    }
}