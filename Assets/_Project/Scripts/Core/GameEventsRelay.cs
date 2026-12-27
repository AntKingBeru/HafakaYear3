// Single hub for every game-wide UnityEvent, grouped by system (Observer pattern). Runs at execution order -100.
using Hafaka.News;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Economy;
using Hafaka.Reviews;
using Hafaka.MiniGame;
using Hafaka.Customers;
using Hafaka.Interactions;
using UnityEngine;
using UnityEngine.Events;

namespace Hafaka.Core
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class GameEventsRelay : MonoBehaviour
    {
        public static GameEventsRelay Instance { get; private set; }

        // NOTE: Safe access for raisers/listeners: if (GameEventsRelay.TryGet(out var relay)) relay.OnX.Invoke(...);
        public static bool TryGet(out GameEventsRelay relay)
        {
            relay = Instance;
            return relay;
        }

        #region Game State
        // NOTE: Raised by PauseController. true = the pause menu is open.
        [field: SerializeField] public UnityEvent<bool> OnPauseChanged { get; private set; } = new();
        // NOTE: Raised by ScreenStateTracker. true = any screen is open (time stops, cursor free, player frozen).
        [field: SerializeField] public UnityEvent<bool> OnScreenStateChanged { get; private set; } = new();
        // NOTE: Raised once by SuspicionMeter when the meter is full – the inspector arrives. The game-over screen opens on this.
        [field: SerializeField] public UnityEvent OnGameOver { get; private set; } = new();
        #endregion

        #region Interaction
        [field: SerializeField] public UnityEvent<Interactable> OnInteractionTargetChanged { get; private set; } = new();
        [field: SerializeField] public UnityEvent<PickupItem> OnItemPickedUp { get; private set; } = new();
        // NOTE: Raised by PlacementSpot.Store – placing, the first half of a swap, and deliveries.
        [field: SerializeField] public UnityEvent<PickupItem, PlacementSpot> OnItemPlaced { get; private set; } = new();
        // NOTE: Raised by PickupItem.Consume when an item leaves the game (sold at the register).
        [field: SerializeField] public UnityEvent<PickupItem> OnItemRemoved { get; private set; } = new();
        // NOTE: Raised by StorageCover when a hiding spot is opened (true) or closed (false).
        [field: SerializeField] public UnityEvent<PlacementSpot, bool> OnSpotAccessChanged { get; private set; } = new();
        #endregion

        #region Time
        // NOTE: Raised by GameClock when a window's end is reached (prep or customer hours) – not when skipped.
        [field: SerializeField] public UnityEvent OnClockWindowElapsed { get; private set; } = new();
        #endregion

        #region Work Day
        [field: SerializeField] public UnityEvent<int> OnWorkDayStarted { get; private set; } = new();
        // NOTE: Raised by ShiftCycleController on every phase change (day, phase). Rent, ordering, the barometer and the PC use it.
        [field: SerializeField] public UnityEvent<int, DayPhase> OnDayPhaseChanged { get; private set; } = new();
        // NOTE: Raised by ShiftRunner (day) when customers start / stop coming.
        [field: SerializeField] public UnityEvent<int> OnCustomerHoursStarted { get; private set; } = new();
        [field: SerializeField] public UnityEvent<int> OnCustomerHoursEnded { get; private set; } = new();
        // NOTE: The player ended the day at the PC. The summary screen opens on this.
        [field: SerializeField] public UnityEvent<DaySummary> OnDaySummaryReady { get; private set; } = new();
        // NOTE: "Continue" after the last shift's summary (last day). The end screen opens on this.
        [field: SerializeField] public UnityEvent<int> OnShiftsCompleted { get; private set; } = new();
        #endregion

        #region Customers
        // NOTE: Starts the customer's patience (CustomerPatienceTimer).
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerArrived { get; private set; } = new();
        // NOTE: Every reason except Skipped produces a review (CustomerReviewer).
        [field: SerializeField] public UnityEvent<CustomerData, CustomerLeaveReason> OnCustomerLeft { get; private set; } = new();
        // NOTE: Raised by CustomerInteractable when the player talks to the customer. The conversation window opens on this.
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerInteractionRequested { get; private set; } = new();
        #endregion

        #region Hacking (Mini-Game)
        // NOTE: (customer – null in test runs, level). Raised for level 1 and again for level 2. The hacking screen opens on this.
        [field: SerializeField] public UnityEvent<CustomerData, RevealTier> OnMiniGameStarted { get; private set; } = new();
        // NOTE: A new pattern is on the board – the first one, or the next after a pattern solve.
        [field: SerializeField] public UnityEvent<GridPattern> OnMiniGamePatternLoaded { get; private set; } = new();
        // NOTE: Enough patterns solved in time. CustomerHacking unlocks that level's info; the screen offers the next step.
        [field: SerializeField] public UnityEvent<MiniGameResult> OnMiniGameLevelPassed { get; private set; } = new();
        // NOTE: Time ran out first. CustomerHacking sends the customer away (HackFailed); the screen closes.
        [field: SerializeField] public UnityEvent<MiniGameResult> OnMiniGameFailed { get; private set; } = new();
        // NOTE: "Back to conversation" after a passed level.
        [field: SerializeField] public UnityEvent<MiniGameResult> OnMiniGameClosed { get; private set; } = new();
        // NOTE: Stopped with no result (the customer left, or the screen was disabled).
        [field: SerializeField] public UnityEvent OnMiniGameCancelled { get; private set; } = new();
        #endregion

        #region Reviews & Suspicion
        // NOTE: Raised by CustomerReviewer when a customer leaves. SuspicionMeter adds the total.
        [field: SerializeField] public UnityEvent<CustomerData, ReviewBreakdown> OnReviewReceived { get; private set; } = new();
        // NOTE: Raised by SuspicionMeter (new value) – at start and after every change. The HUD meter shows it.
        [field: SerializeField] public UnityEvent<int> OnSuspicionChanged { get; private set; } = new();
        #endregion

        #region Economy
        [field: SerializeField] public UnityEvent<int> OnMoneyChanged { get; private set; } = new();
        // NOTE: (customer, item, sale value)
        [field: SerializeField] public UnityEvent<CustomerData, ItemDefinition, int> OnItemSold { get; private set; } = new();
        // NOTE: (item, quantity, total cost)
        [field: SerializeField] public UnityEvent<ItemDefinition, int, int> OnSupplyPurchased { get; private set; } = new();
        // NOTE: Raised by RentLedger (rent still owed; 0 = just paid).
        [field: SerializeField] public UnityEvent<int> OnRentChanged { get; private set; } = new();
        #endregion

        #region Supplier
        [field: SerializeField] public UnityEvent<string> OnCodeWordIssued { get; private set; } = new();
        // NOTE: Raised each morning: the shift's preset items plus yesterday's order. DeliveryZone spawns them.
        [field: SerializeField] public UnityEvent<ItemDefinition[]> OnSupplyDelivered { get; private set; } = new();
        #endregion
        
        #region PC
        // NOTE: Raised by PcTerminal when the player presses the PC. PcScreen opens on this.
        [field: SerializeField] public UnityEvent OnPcUseRequested { get; private set; } = new();
        // NOTE: Raised by PcScreen. true = in use, false = closed. PcCameraFocus moves the camera.
        [field: SerializeField] public UnityEvent<bool> OnPcStateChanged { get; private set; } = new();
        #endregion

        #region News
        // NOTE: Raised by NewsDesk each morning from day 2 on, after the ban changes were applied.
        [field: SerializeField] public UnityEvent<NewspaperIssue> OnNewspaperPublished { get; private set; } = new();
        #endregion

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Debug.LogWarning("[GameEventsRelay] Duplicate relay found – removing it.", this);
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
}