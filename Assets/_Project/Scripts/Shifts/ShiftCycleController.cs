using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Economy;
using Hafaka.Inspection;
using Hafaka.Supplier;
using Hafaka.TimeSystem;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class ShiftCycleController : MonoBehaviour
    {
        [Tooltip("Runs the clock for the prep and after-hours phases (customer hours use it through the runner).")]
        [SerializeField] private GameClock clock;
        [SerializeField] private ShiftRunner runner;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private InspectorScheduler inspectors;
        [SerializeField] private CustomerSourceProvider customerSources;
        [SerializeField] private WorkDayLedger ledger;

        public int Day { get; private set; }
        public DayPhase Phase { get; private set; } = DayPhase.None;
        
        private DayPhase _queuedPhase = DayPhase.None;

        private void Awake()
        {
            if (!clock || !runner || !supplier || !inspectors || !customerSources || !ledger)
                Debug.LogError("[ShiftCycleController] Clock, Runner, Supplier, Inspectors, Customer Sources and Ledger must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnSupplierVisitFinished.AddListener(HandleSupplierVisitFinished);
            relay.OnClockWindowElapsed.AddListener(HandleClockWindowElapsed);
            relay.OnCustomerHoursEnded.AddListener(HandleCustomerHoursEnded);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnSupplierVisitFinished.RemoveListener(HandleSupplierVisitFinished);
            relay.OnClockWindowElapsed.RemoveListener(HandleClockWindowElapsed);
            relay.OnCustomerHoursEnded.RemoveListener(HandleCustomerHoursEnded);
        }
        
        private void Start() => _queuedPhase = DayPhase.Supplier;

        private void Update()
        {
            if (_queuedPhase == DayPhase.None)
                return;
            DayPhase next = _queuedPhase;
            _queuedPhase = DayPhase.None;
            EnterPhase(next);
        }

        // NOTE: The summary screen calls this when the player continues.
        public void AcknowledgeSummary()
        {
            if (Phase == DayPhase.Summary)
                _queuedPhase = DayPhase.Supplier;
        }

        private void EnterPhase(DayPhase phase)
        {
            Phase = phase;
            GameEventsRelay.TryGet(out GameEventsRelay relay);

            if (phase == DayPhase.Supplier)
            {
                Day++;
                if (relay)
                    relay.OnWorkDayStarted.Invoke(Day);
            }
            if (relay)
                relay.OnDayPhaseChanged.Invoke(Day, phase);

            switch (phase)
            {
                case DayPhase.Supplier:
                    supplier.BeginVisit();
                    break;
                case DayPhase.Prep:
                case DayPhase.AfterHours:
                    Vector2 window = GameConfig.Shifts.GetWindowMinutes(phase);
                    clock.StartWindow(Day, window.x, window.y);
                    break;
                case DayPhase.CustomerHours:
                    runner.Begin(Day, customerSources.DaySource, inspectors.GetPlan(Day));
                    break;
                case DayPhase.Summary:
                    if (relay)
                        relay.OnDaySummaryReady.Invoke(ledger.BuildSummary());
                    break;
            }
        }

        private void HandleSupplierVisitFinished()
        {
            if (Phase == DayPhase.Supplier)
                _queuedPhase = DayPhase.Prep;
        }
        
        private void HandleClockWindowElapsed()
        {
            _queuedPhase = Phase switch
            {
                DayPhase.Prep => DayPhase.CustomerHours,
                DayPhase.AfterHours => DayPhase.Summary,
                _ => _queuedPhase
            };
        }

        private void HandleCustomerHoursEnded(int day)
        {
            if (Phase == DayPhase.CustomerHours)
                _queuedPhase = DayPhase.AfterHours;
        }
    }
}