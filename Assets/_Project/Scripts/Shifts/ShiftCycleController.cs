// Drives the work-day loop (State pattern): Supplier -> Day shift -> Night shift (if anything is scheduled)
// -> Summary -> next day.
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Economy;
using Hafaka.Inspection;
using Hafaka.Supplier;
using UnityEngine;

namespace Hafaka.Shifts
{
    public enum CyclePhase { None, Supplier, DayShift, NightShift, Summary }

    public class ShiftCycleController : MonoBehaviour
    {
        [SerializeField] private ShiftRunner runner;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private InspectorScheduler inspectors;
        [SerializeField] private CustomerSourceProvider customerSources;
        [SerializeField] private NightShiftRoster nightRoster;
        [SerializeField] private WorkDayLedger ledger;

        public int Day { get; private set; }
        public CyclePhase Phase { get; private set; } = CyclePhase.None;

        // NOTE: Whether tonight has a night shift: anyone (non-snitch) was sent, or an inspector is due tonight.
        public bool IsNightShiftNeeded =>
            nightRoster.EligibleCount > 0 ||
            inspectors.GetPlan(new ShiftId(Day, ShiftType.Night), hasCustomers: false) != InspectorPlan.None;

        // NOTE: Transitions are queued and applied in Update – never inside an event callback (no re-entrant states).
        private CyclePhase _queuedPhase = CyclePhase.None;

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnSupplierVisitFinished.AddListener(HandleSupplierVisitFinished);
            relay.OnShiftEnded.AddListener(HandleShiftEnded);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnSupplierVisitFinished.RemoveListener(HandleSupplierVisitFinished);
            relay.OnShiftEnded.RemoveListener(HandleShiftEnded);
        }

        // NOTE: The game opens with the supplier on day 1 (first code word and starting stock).
        private void Start() => _queuedPhase = CyclePhase.Supplier;

        private void Update()
        {
            if (_queuedPhase == CyclePhase.None)
                return;
            CyclePhase next = _queuedPhase;
            _queuedPhase = CyclePhase.None;
            EnterPhase(next);
        }

        // NOTE: The summary screen calls this when the player continues.
        public void AcknowledgeSummary()
        {
            if (Phase == CyclePhase.Summary)
                _queuedPhase = CyclePhase.Supplier;
        }

        private void EnterPhase(CyclePhase phase)
        {
            Phase = phase;
            switch (phase)
            {
                case CyclePhase.Supplier:
                    BeginWorkDay();
                    break;
                case CyclePhase.DayShift:
                    StartShift(ShiftType.Day);
                    break;
                case CyclePhase.NightShift:
                    StartShift(ShiftType.Night);
                    break;
                case CyclePhase.Summary:
                    if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                        relay.OnDaySummaryReady.Invoke(ledger.BuildSummary());
                    break;
            }
        }

        private void BeginWorkDay()
        {
            Day++;
            nightRoster.Clear(); // NOTE: Anyone who didn't get a turn last night is gone.
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnWorkDayStarted.Invoke(Day); // NOTE: Resets the ledger before any purchase.
            supplier.BeginVisit();
        }

        private void StartShift(ShiftType type)
        {
            var shift = new ShiftId(Day, type);
            ICustomerSource source = customerSources.GetSource(type);
            InspectorPlan plan = inspectors.GetPlan(shift, source.RemainingCount > 0);
            runner.Begin(shift, source, plan);
        }

        private void HandleSupplierVisitFinished()
        {
            if (Phase == CyclePhase.Supplier)
                _queuedPhase = CyclePhase.DayShift;
        }

        // NOTE: Day goes straight into night if anyone was sent or an inspector is due; otherwise to the summary.
        private void HandleShiftEnded(ShiftId shift)
        {
            if (shift.Type == ShiftType.Day)
                _queuedPhase = IsNightShiftNeeded ? CyclePhase.NightShift : CyclePhase.Summary;
            else
                _queuedPhase = CyclePhase.Summary;
        }
    }
}