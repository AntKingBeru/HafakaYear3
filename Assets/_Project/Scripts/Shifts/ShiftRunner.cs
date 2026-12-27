// Runs a shift's customer hours: customers arrive one at a time with a short gap until closing; at closing the customer
// at the window finishes first, then customer hours end.
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.TimeSystem;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class ShiftRunner : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        [SerializeField] private CustomerWindow window;

        private ICustomerSource _source;
        private bool _timeElapsed; // NOTE: Closing time reached – only waiting for the current customer to finish.
        private bool _arrivalPending; // NOTE: Someone is on their way and arrives at _nextArrivalSecond.
        private float _nextArrivalSecond;

        public int CurrentDay { get; private set; }
        public bool IsRunning { get; private set; }

        private void Awake()
        {
            if (!clock || !window)
                Debug.LogError("[ShiftRunner] Clock and Window must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnClockWindowElapsed.AddListener(HandleClockWindowElapsed);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnClockWindowElapsed.RemoveListener(HandleClockWindowElapsed);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
        }

        // NOTE: Called by ShiftCycleController. The first customer arrives right at opening time.
        public void Begin(int day, ICustomerSource source)
        {
            CurrentDay = day;
            _source = source;
            _timeElapsed = false;
            _arrivalPending = false;
            IsRunning = true;

            var hours = GameConfig.Shifts.GetWindow(day, DayPhase.CustomerHours);
            clock.StartWindow(day, hours.x, hours.y);
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnCustomerHoursStarted.Invoke(day);

            TryBringNextCustomer();
        }

        // NOTE: Debug/cheat use. The customer at the window leaves WITHOUT a review (Skipped), then customer hours end.
        public void EndEarly()
        {
            if (!IsRunning)
                return;
            if (window.CurrentCustomer != null)
                window.Dismiss(CustomerLeaveReason.Skipped);
            EndCustomerHours(skipRemainingTime: true);
        }

        // NOTE: Compared with the clock, so an arrival waits whenever the clock is frozen.
        private void Update()
        {
            if (!IsRunning || _timeElapsed || !_arrivalPending)
                return;
            if (clock.CurrentSecond < _nextArrivalSecond)
                return;

            _arrivalPending = false;
            TryBringNextCustomer();
        }

        private void TryBringNextCustomer()
        {
            if (window.IsOccupied)
            {
                Debug.LogWarning("[ShiftRunner] Tried to bring a customer while the window was occupied.", this);
                return;
            }

            // NOTE: Only a limited source can run dry – close early.
            if (_source is not { RemainingCount: > 0 })
            {
                EndCustomerHours(skipRemainingTime: true);
                return;
            }

            if (_source.TryGetNext(out var customer))
                window.Present(customer);
            else
                ScheduleNextArrival(); // NOTE: Creation failed (already logged) – try again later instead of stalling.
        }

        // NOTE: Never at or after closing time.
        private void ScheduleNextArrival()
        {
            _nextArrivalSecond = clock.CurrentSecond + GameConfig.Shifts.GetRandomCustomerGap();
            _arrivalPending = _nextArrivalSecond < clock.EndSecond;
        }

        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (!IsRunning)
                return;

            if (_timeElapsed)
            {
                EndCustomerHours(skipRemainingTime: false);
                return;
            }

            if (_source == null || _source.RemainingCount == 0)
            {
                EndCustomerHours(skipRemainingTime: true);
                return;
            }

            ScheduleNextArrival();
        }

        // NOTE: Raised for prep too – only customer hours matter here (IsRunning).
        private void HandleClockWindowElapsed()
        {
            if (!IsRunning)
                return;
            _timeElapsed = true;
            _arrivalPending = false; // NOTE: Nobody arrives after closing.
            if (!window.IsOccupied)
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

            // NOTE: Last call – ShiftCycleController queues after-hours for its Update.
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnCustomerHoursEnded.Invoke(CurrentDay);
        }
    }
}