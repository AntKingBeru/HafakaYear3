// Drives the work-day loop (State pattern): Supplier -> Prep -> Customer hours -> After hours -> Summary -> next day.
// Day 1 waits until the UI is ready (StartupGate).
using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Supplier;
using Hafaka.Customers;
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
        [SerializeField] private CustomerSourceProvider customerSources;
        [SerializeField] private WorkDayLedger ledger;

        public int Day { get; private set; }
        public DayPhase Phase { get; private set; } = DayPhase.None;

        // NOTE: Transitions are queued and applied in Update – never inside an event callback (no re-entrant states).
        private DayPhase _queuedPhase = DayPhase.None;
        private bool _isStarted; // NOTE: False until the UI is ready (or the timeout passed) – day 1 waits for it.
        private float _startupDeadline = -1f; // NOTE: Real time (realtimeSinceStartup) to give up waiting. -1 = not set yet.

        private void Awake()
        {
            if (!clock || !runner || !supplier || !customerSources || !ledger)
                Debug.LogError("[ShiftCycleController] Clock, Runner, Supplier, Customer Sources and Ledger must be assigned.", this);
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

        // NOTE: The game opens with the supplier on day 1 (first code word and starting stock) – once the UI is ready.
        private void Start() => _queuedPhase = DayPhase.Supplier;

        private void Update()
        {
            if (_queuedPhase == DayPhase.None)
                return;
            if (!_isStarted && !TryFinishStartup())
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

        // NOTE: After a scene load the UI panels attach a frame or more late; starting before that would make the supplier
        // screen, clock and code word miss their one-shot events. The deadline is set on the first waiting frame, so the
        // load stutter itself can't trip it.
        private bool TryFinishStartup()
        {
            if (!StartupGate.IsOpen)
            {
                if (_startupDeadline < 0f)
                    _startupDeadline = Time.realtimeSinceStartup + GameConfig.DebugOptions.StartupTimeoutSeconds;
                if (Time.realtimeSinceStartup < _startupDeadline)
                    return false;

                Debug.LogWarning($"[ShiftCycleController] Starting day 1 without these UI views – they never loaded: " +
                                 $"{StartupGate.DescribeBlockers()}", this);
            }
            _isStarted = true;
            return true;
        }

        private void EnterPhase(DayPhase phase)
        {
            Phase = phase;
            GameEventsRelay.TryGet(out GameEventsRelay relay);

            if (phase == DayPhase.Supplier)
            {
                Day++;
                if (relay)
                    relay.OnWorkDayStarted.Invoke(Day); // NOTE: Resets the ledger before any purchase.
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
                    runner.Begin(Day, customerSources.DaySource);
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

        // NOTE: Only the quiet phases end here – the end of customer hours belongs to the runner (it waits for the customer).
        private void HandleClockWindowElapsed()
        {
            if (Phase == DayPhase.Prep)
                _queuedPhase = DayPhase.CustomerHours;
            else if (Phase == DayPhase.AfterHours)
                _queuedPhase = DayPhase.Summary;
        }

        private void HandleCustomerHoursEnded(int day)
        {
            if (Phase == DayPhase.CustomerHours)
                _queuedPhase = DayPhase.AfterHours;
        }
    }
}