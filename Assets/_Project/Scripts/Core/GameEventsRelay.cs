using Hafaka.Customers;
using Hafaka.Economy;
using Hafaka.Interactions;
using Hafaka.Items;
using Hafaka.MiniGame;
using Hafaka.Shifts;
using Hafaka.TimeSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Hafaka.Core
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class GameEventsRelay : MonoBehaviour
    {
        // NOTE: Singleton. Listeners subscribe in OnEnable and must null-check Instance in OnDisable (teardown order).
        public static GameEventsRelay Instance { get; private set; }
        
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
        // NOTE: Raised by GameClock once per whole in-game minute during a shift.
        [field: SerializeField] public UnityEvent<GameTime> OnMinuteTick { get; private set; } = new();
        // NOTE: Raised by GameClock for every full hour passed (not the shift's opening hour).
        [field: SerializeField] public UnityEvent<GameTime> OnHourMark { get; private set; } = new();
        // NOTE: Raised by GameClock when the shift's end time is reached (not when it's skipped).
        [field: SerializeField] public UnityEvent OnShiftTimeElapsed { get; private set; } = new();
        #endregion
        
        #region Shift Cycle
        [field: SerializeField] public UnityEvent<int> OnWorkDayStarted { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ShiftId> OnShiftStarted { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ShiftId> OnShiftEnded { get; private set; } = new();
        [field: SerializeField] public UnityEvent<DaySummary> OnDaySummaryReady { get; private set; } = new();
        #endregion

        #region Customers
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerArrived { get; private set; } = new();
        [field: SerializeField] public UnityEvent<CustomerData, CustomerLeaveReason> OnCustomerLeft { get; private set; } = new();
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerSentToNight { get; private set; } = new();
        // NOTE: Guarantees an inspector next shift (handled by InspectorScheduler).
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerSnitched { get; private set; } = new();
        // NOTE: Raised by CustomerInteractable when the player clicks the customer. The customer menu opens on this.
        [field: SerializeField] public UnityEvent<CustomerData> OnCustomerInteractionRequested { get; private set; } = new();
        #endregion
        
        #region Mini-Game
        [field: SerializeField] public UnityEvent<CustomerData> OnMiniGameStarted { get; private set; } = new();
        [field: SerializeField] public UnityEvent<GridPattern> OnMiniGamePatternLoaded { get; private set; } = new();
        [field: SerializeField] public UnityEvent<MiniGameResult> OnMiniGameTimeUp { get; private set; } = new();
        [field: SerializeField] public UnityEvent<MiniGameResult> OnMiniGameClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent OnMiniGameCancelled { get; private set; } = new();
        #endregion

        #region Economy
        [field: SerializeField] public UnityEvent<int> OnMoneyChanged { get; private set; } = new();
        // NOTE: (customer, item, sale value)
        [field: SerializeField] public UnityEvent<CustomerData, ItemDefinition, int> OnItemSold { get; private set; } = new();
        // NOTE: (item, quantity, total cost)
        [field: SerializeField] public UnityEvent<ItemDefinition, int, int> OnSupplyPurchased { get; private set; } = new();
        #endregion

        #region Supplier
        [field: SerializeField] public UnityEvent OnSupplierArrived { get; private set; } = new();
        [field: SerializeField] public UnityEvent<string> OnCodeWordIssued { get; private set; } = new();
        // NOTE: Everything ordered this visit.
        [field: SerializeField] public UnityEvent<ItemDefinition[]> OnSupplyDelivered { get; private set; } = new();
        [field: SerializeField] public UnityEvent OnSupplierVisitFinished { get; private set; } = new();
        #endregion

        #region Inspection
        [field: SerializeField] public UnityEvent OnInspectorArrived { get; private set; } = new();
        [field: SerializeField] public UnityEvent OnInspectionCompleted { get; private set; } = new();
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