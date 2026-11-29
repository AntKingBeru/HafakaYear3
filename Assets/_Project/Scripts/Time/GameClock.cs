using Hafaka.Core;
using UnityEngine;

namespace Hafaka.TimeSystem
{
    public class GameClock : MonoBehaviour
    {
        public int Day { get; private set; }
        public float CurrentMinute { get; private set; }
        public float EndMinute { get; private set; }
        public bool IsRunning { get; private set; }
        public GameTime Now => new(Day, CurrentMinute);
        
        private bool _isScreenOpen;
        
        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnScreenStateChanged.AddListener(HandleScreenStateChanged);
        }
        
        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnScreenStateChanged.RemoveListener(HandleScreenStateChanged);
        }
        
        // NOTE: Called by ShiftRunner. No hour mark for the opening minute – the runner handles the first arrival itself.
        public void StartShift(int day, float startMinute, float endMinute)
        {
            Day = day;
            CurrentMinute = startMinute;
            EndMinute = Mathf.Max(startMinute, endMinute);
            IsRunning = true;
            RaiseMinuteTick(Mathf.FloorToInt(CurrentMinute));
        }
        
        public void Stop() => IsRunning = false;
        
        // NOTE: Jumps to the end of the shift (ended early). Does NOT raise OnShiftTimeElapsed.
        public void SkipToEnd()
        {
            IsRunning = false;
            CurrentMinute = EndMinute;
            RaiseMinuteTick(Mathf.FloorToInt(CurrentMinute));
        }
        
        private void Update()
        {
            if (!IsRunning || _isScreenOpen)
                return;

            int previousWhole = Mathf.FloorToInt(CurrentMinute);
            CurrentMinute = Mathf.Min(CurrentMinute + Time.deltaTime * GameConfig.Clock.MinutesPerRealSecond, EndMinute);
            int currentWhole = Mathf.FloorToInt(CurrentMinute);

            // NOTE: One event per whole minute so a long frame never skips an hour mark. Stops if a listener ended the shift.
            for (var minute = previousWhole + 1; minute <= currentWhole && IsRunning; minute++)
            {
                RaiseMinuteTick(minute);
                if (minute % 60 == 0 && IsRunning)
                    RaiseHourMark(minute);
            }

            if (IsRunning && CurrentMinute >= EndMinute)
            {
                IsRunning = false;
                if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                    relay.OnShiftTimeElapsed.Invoke();
            }
        }
        
        private void HandleScreenStateChanged(bool isAnyScreenOpen) => _isScreenOpen = isAnyScreenOpen;

        private void RaiseMinuteTick(int minute)
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMinuteTick.Invoke(new GameTime(Day, minute));
        }

        private void RaiseHourMark(int minute)
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnHourMark.Invoke(new GameTime(Day, minute));
        }
    }
}