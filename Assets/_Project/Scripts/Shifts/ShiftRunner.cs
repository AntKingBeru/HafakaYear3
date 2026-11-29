// Runs one shift: visitors arrive one at a time with a 2-4 minute gap until closing, the inspector is placed,
// and the shift ends on time (or early).
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Inspection;
using Hafaka.TimeSystem;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class ShiftRunner : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        [SerializeField] private CustomerWindow window;
        [SerializeField] private InspectionController inspection;

        private readonly InspectorArrivalPicker _inspectorPicker = new();
        private ICustomerSource _source;
        private InspectorPlan _inspectorPlan;
        private int _arrivalCount; // NOTE: Visitors who reached the window this shift.
        private bool _inspectorHandled;
        private bool _timeElapsed; // NOTE: Time's up – only waiting for the current visitor to finish.
        private bool _arrivalPending; // NOTE: Someone is on their way and arrives at _nextArrivalMinute.
        private float _nextArrivalMinute;

        public ShiftId CurrentShift { get; private set; }
        public bool IsRunning { get; private set; }

        private bool InspectorStillDue => _inspectorPlan != InspectorPlan.None && !_inspectorHandled;

        private void Awake()
        {
            if (!clock || !window || !inspection)
                Debug.LogError("[ShiftRunner] Clock, Window and Inspection must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnShiftTimeElapsed.AddListener(HandleShiftTimeElapsed);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
            relay.OnInspectionCompleted.AddListener(HandleInspectionCompleted);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnShiftTimeElapsed.RemoveListener(HandleShiftTimeElapsed);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
            relay.OnInspectionCompleted.RemoveListener(HandleInspectionCompleted);
        }

        // NOTE: Called by ShiftCycleController. The first visitor arrives right at opening time.
        public void Begin(ShiftId shift, ICustomerSource source, InspectorPlan inspectorPlan)
        {
            CurrentShift = shift;
            _source = source;
            _inspectorPlan = inspectorPlan;
            _arrivalCount = 0;
            _inspectorHandled = false;
            _timeElapsed = false;
            _arrivalPending = false;
            IsRunning = true;

            Vector2 hours = GameConfig.Shifts.GetWindowMinutes(shift.Type);
            clock.StartShift(shift.Day, hours.x, hours.y);
            _inspectorPicker.Reset(shift.Type, hours.x, hours.y);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnShiftStarted.Invoke(shift);

            TryBringNextVisitor();
        }
        
        public void EndEarly()
        {
            if (!IsRunning)
                return;
            _inspectorHandled = true; // NOTE: First, so a leaving visitor can't bring a due inspector in.

            // NOTE: Completing the inspection ends the shift through HandleInspectionCompleted and frees the controller.
            if (window.IsInspectorPresent)
                inspection.Complete();
            if (window.IsInspectorPresent)
                window.ClearInspector(); // NOTE: Safety net – the window must be empty for the next shift.
            if (window.CurrentCustomer != null)
                window.Dismiss(CustomerLeaveReason.Dismissed);

            EndShift(skipRemainingTime: true); // NOTE: Does nothing if the steps above already ended the shift.
        }

        // NOTE: Checked every frame against the clock's exact time, so decimal gaps are respected.
        // The clock is frozen while a screen is open, so a due arrival waits too.
        private void Update()
        {
            if (!IsRunning || _timeElapsed || !_arrivalPending)
                return;
            if (clock.CurrentMinute < _nextArrivalMinute)
                return;

            _arrivalPending = false;
            TryBringNextVisitor();
        }

        private void TryBringNextVisitor()
        {
            if (window.IsOccupied)
            {
                Debug.LogWarning("[ShiftRunner] Tried to bring a visitor while the window was occupied.", this);
                return;
            }

            if (ShouldInspectorArriveNow())
            {
                BringInspector();
                return;
            }

            if (_source.RemainingCount > 0)
            {
                if (_source.TryGetNext(out CustomerData customer))
                {
                    _arrivalCount++;
                    window.Present(customer);
                }
                else
                {
                    ScheduleNextArrival(); // NOTE: Creation failed (already logged) – try again later instead of stalling.
                }
                return;
            }

            // NOTE: Nobody left to come (night list used up): the inspector if still due, otherwise end early.
            if (InspectorStillDue)
                BringInspector();
            else
                EndShift(skipRemainingTime: true);
        }

        private bool ShouldInspectorArriveNow()
        {
            if (!InspectorStillDue)
                return false;

            switch (_inspectorPlan)
            {
                case InspectorPlan.OnlyVisitor:
                    return true;
                case InspectorPlan.ReplaceRandomCustomer:
                    return _inspectorPicker.ShouldReplaceNow(_arrivalCount, _source.RemainingCount, clock.CurrentMinute);
                default:
                    return false; // NOTE: AtEndOfShift is handled when the shift's time is up.
            }
        }

        // NOTE: Next visitor arrives 2-4 in-game minutes from now – but never at or after closing time.
        private void ScheduleNextArrival()
        {
            _nextArrivalMinute = clock.CurrentMinute + GameConfig.Shifts.GetRandomCustomerGap();
            _arrivalPending = _nextArrivalMinute < clock.EndMinute;
        }

        private void BringInspector()
        {
            _inspectorHandled = true;
            _arrivalPending = false;

            // NOTE: At night the inspector takes a customer's place – that customer never shows up.
            if (CurrentShift.Type == ShiftType.Night && _inspectorPlan == InspectorPlan.ReplaceRandomCustomer
                && _source.TryGetNext(out CustomerData replaced))
                Debug.Log($"[ShiftRunner] The inspector replaced {replaced}.");

            window.PresentInspector();
            inspection.Begin(); // NOTE: Must stay the last call – completion ends the shift.
        }

        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (!IsRunning)
                return;

            if (_timeElapsed)
            {
                TryFinishAfterTimeElapsed();
                return;
            }

            // NOTE: Night list used up and no inspector due – end now and skip the rest of the night.
            if (_source.RemainingCount == 0 && !InspectorStillDue)
            {
                EndShift(skipRemainingTime: true);
                return;
            }

            ScheduleNextArrival();
        }

        // NOTE: The inspector cancels everyone still to come and ends the shift early.
        private void HandleInspectionCompleted()
        {
            if (!IsRunning)
                return;
            window.ClearInspector();
            EndShift(skipRemainingTime: true);
        }

        private void HandleShiftTimeElapsed()
        {
            if (!IsRunning)
                return;
            _timeElapsed = true;
            _arrivalPending = false; // NOTE: Nobody arrives after closing.
            TryFinishAfterTimeElapsed();
        }

        // NOTE: The current visitor finishes first, then a due inspector comes (scheduled, or backstop), then the shift ends.
        private void TryFinishAfterTimeElapsed()
        {
            if (window.IsOccupied)
                return;
            if (InspectorStillDue)
            {
                BringInspector();
                return;
            }
            EndShift(skipRemainingTime: false);
        }

        private void EndShift(bool skipRemainingTime)
        {
            if (!IsRunning)
                return;
            IsRunning = false;
            _arrivalPending = false;

            if (skipRemainingTime)
                clock.SkipToEnd();
            else
                clock.Stop();

            // NOTE: Last call – ShiftCycleController queues the next phase for its Update.
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnShiftEnded.Invoke(CurrentShift);
        }
    }
}