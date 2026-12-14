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
        private int _arrivalCount;
        private bool _inspectorHandled;
        private bool _timeElapsed;
        private bool _arrivalPending;
        private float _nextArrivalMinute;

        public int CurrentDay { get; private set; }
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
            relay.OnClockWindowElapsed.AddListener(HandleClockWindowElapsed);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
            relay.OnInspectionCompleted.AddListener(HandleInspectionCompleted);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnClockWindowElapsed.RemoveListener(HandleClockWindowElapsed);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
            relay.OnInspectionCompleted.RemoveListener(HandleInspectionCompleted);
        }
        
        public void Begin(int day, ICustomerSource source, InspectorPlan inspectorPlan)
        {
            CurrentDay = day;
            _source = source;
            _inspectorPlan = inspectorPlan;
            _arrivalCount = 0;
            _inspectorHandled = false;
            _timeElapsed = false;
            _arrivalPending = false;
            IsRunning = true;

            Vector2 hours = GameConfig.Shifts.GetWindowMinutes(DayPhase.CustomerHours);
            clock.StartWindow(day, hours.x, hours.y);
            _inspectorPicker.Reset(hours.x, hours.y);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerHoursStarted.Invoke(day);

            TryBringNextVisitor();
        }
        
        public void EndEarly()
        {
            if (!IsRunning)
                return;
            _inspectorHandled = true;
            
            if (window.IsInspectorPresent)
                inspection.Complete();
            if (window.IsInspectorPresent)
                window.ClearInspector();
            if (window.CurrentCustomer != null)
                window.Dismiss(CustomerLeaveReason.Dismissed);

            EndCustomerHours(skipRemainingTime: true);
        }
        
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
                    ScheduleNextArrival();
                }
                return;
            }
            
            if (InspectorStillDue)
                BringInspector();
            else
                EndCustomerHours(skipRemainingTime: true);
        }
        
        private bool ShouldInspectorArriveNow() =>
            InspectorStillDue && _inspectorPlan == InspectorPlan.ReplaceRandomCustomer &&
            _inspectorPicker.ShouldReplaceNow(_arrivalCount, clock.CurrentMinute);
        
        private void ScheduleNextArrival()
        {
            _nextArrivalMinute = clock.CurrentMinute + GameConfig.Shifts.GetRandomCustomerGap();
            _arrivalPending = _nextArrivalMinute < clock.EndMinute;
        }

        private void BringInspector()
        {
            _inspectorHandled = true;
            _arrivalPending = false;
            window.PresentInspector();
            inspection.Begin();
        }

        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (!IsRunning)
                return;

            if (_timeElapsed)
            {
                TryFinishAfterClosing();
                return;
            }
            
            if (_source.RemainingCount == 0 && !InspectorStillDue)
            {
                EndCustomerHours(skipRemainingTime: true);
                return;
            }

            ScheduleNextArrival();
        }
        
        private void HandleInspectionCompleted()
        {
            if (!IsRunning)
                return;
            window.ClearInspector();
            EndCustomerHours(skipRemainingTime: true);
        }
        
        private void HandleClockWindowElapsed()
        {
            if (!IsRunning)
                return;
            _timeElapsed = true;
            _arrivalPending = false;
            TryFinishAfterClosing();
        }
        
        private void TryFinishAfterClosing()
        {
            if (window.IsOccupied)
                return;
            if (InspectorStillDue)
            {
                BringInspector();
                return;
            }
            EndCustomerHours(skipRemainingTime: false);
        }

        private void EndCustomerHours(bool skipRemainingTime)
        {
            if (!IsRunning)
                return;
            IsRunning = false;
            _arrivalPending = false;
            
            if (skipRemainingTime)
                clock.SkipToEnd();
            else
                clock.Stop();
            
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerHoursEnded.Invoke(CurrentDay);
        }
    }
}