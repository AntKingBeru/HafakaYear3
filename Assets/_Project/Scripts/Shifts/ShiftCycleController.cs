// Drives the work-day loop (State pattern): Prep (if the shift has any) -> Customer hours -> After hours -> Summary ->
// next shift, and announces when the last shift is done. Day 1 waits until the UI is ready (StartupGate).
using Hafaka.Core;
using Hafaka.News;
using Hafaka.Economy;
using Hafaka.Supplier;
using Hafaka.CodeWords;
using Hafaka.Customers;
using Hafaka.TimeSystem;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class ShiftCycleController : MonoBehaviour
    {
        [Tooltip("Runs the clock for prep (customer hours use it through the runner).")]
        [SerializeField] private GameClock clock;
        [SerializeField] private ShiftRunner runner;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private CustomerSourceProvider customerSources;
        [SerializeField] private WorkDayLedger ledger;
        [SerializeField] private CodeWordLedger codeWords;
        [SerializeField] private NewsDesk news;

        public int Day { get; private set; }
        public DayPhase Phase { get; private set; } = DayPhase.None;
        public bool IsLastShift => !GameConfig.Shifts.HasDay(Day + 1);

        // NOTE: Transitions are queued and applied in Update – never inside an event callback (no re-entrant states).
        private DayPhase _queuedPhase = DayPhase.None;
        private bool _isStarted; // NOTE: False until the UI is ready (or the timeout passed).
        private float _startupDeadline = -1f; // NOTE: Real time to give up waiting. -1 = not set yet.

        private void Awake()
        {
            if (!clock || !runner || !supplier || !customerSources || !ledger || !codeWords || !news)
                Debug.LogError("[ShiftCycleController] Clock, Runner, Supplier, Customer Sources, Ledger, Code Words and News must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnClockWindowElapsed.AddListener(HandleClockWindowElapsed);
            relay.OnCustomerHoursEnded.AddListener(HandleCustomerHoursEnded);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnClockWindowElapsed.RemoveListener(HandleClockWindowElapsed);
            relay.OnCustomerHoursEnded.RemoveListener(HandleCustomerHoursEnded);
        }

        private void Start() => _queuedPhase = DayPhase.Prep;

        private void Update()
        {
            if (_queuedPhase == DayPhase.None)
                return;
            if (!_isStarted && !TryFinishStartup())
                return;

            var next = _queuedPhase;
            _queuedPhase = DayPhase.None;
            EnterPhase(next);
        }

        // NOTE: The PC's "End day" button.
        public void EndDay()
        {
            if (Phase == DayPhase.AfterHours)
                _queuedPhase = DayPhase.Summary;
        }

        // NOTE: The summary screen's "Continue": the next shift, or the end of the game after the last one.
        public void AcknowledgeSummary()
        {
            if (Phase != DayPhase.Summary || _queuedPhase != DayPhase.None)
                return;
            if (GameConfig.Shifts.HasDay(Day + 1))
            {
                _queuedPhase = DayPhase.Prep;
                return;
            }

            Phase = DayPhase.None; // NOTE: Before the event, so a second click can't finish the game twice.
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnShiftsCompleted.Invoke(Day);
        }

        // NOTE: After a scene load the UI panels attach a frame or more late; starting before that would make the views miss
        // their one-shot events. The deadline is set on the first waiting frame, so the load stutter itself can't trip it.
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
            GameEventsRelay.TryGet(out var relay);

            // NOTE: Every day starts here. Shifts without prep time open right away.
            if (phase == DayPhase.Prep)
            {
                BeginNewDay(relay);
                if (!GameConfig.Shifts.GetDay(Day).HasPrep)
                    phase = DayPhase.CustomerHours;
            }

            Phase = phase;
            if (relay)
                relay.OnDayPhaseChanged.Invoke(Day, phase);

            switch (phase)
            {
                case DayPhase.Prep:
                    var window = GameConfig.Shifts.GetWindow(Day, phase);
                    clock.StartWindow(Day, window.x, window.y);
                    break;
                case DayPhase.CustomerHours:
                    runner.Begin(Day, customerSources.DaySource);
                    break;
                case DayPhase.Summary:
                    if (relay)
                        relay.OnDaySummaryReady.Invoke(ledger.BuildSummary());
                    break;
                // NOTE: AfterHours has no clock – it lasts until EndDay().
            }
        }

        // NOTE: Order matters: reset the ledger, then the news (bans decide what customers want), then the delivery.
        private void BeginNewDay(GameEventsRelay relay)
        {
            Day++;
            if (relay)
                relay.OnWorkDayStarted.Invoke(Day);
            codeWords.IssueNewWord();
            news.StartDay(Day);
            supplier.DeliverForDay(GameConfig.Shifts.GetDay(Day).PresetItems);
        }

        // NOTE: Only prep ends here – the end of customer hours belongs to the runner (it waits for the customer).
        private void HandleClockWindowElapsed()
        {
            if (Phase == DayPhase.Prep)
                _queuedPhase = DayPhase.CustomerHours;
        }

        private void HandleCustomerHoursEnded(int day)
        {
            if (Phase == DayPhase.CustomerHours)
                _queuedPhase = DayPhase.AfterHours;
        }
    }
}