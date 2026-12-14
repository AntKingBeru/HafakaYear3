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
        
        public void StartWindow(int day, float startMinute, float endMinute)
        {
            Day = day;
            CurrentMinute = startMinute;
            EndMinute = Mathf.Max(startMinute, endMinute);
            IsRunning = true;
            RaiseMinuteTick(Mathf.FloorToInt(CurrentMinute));
        }

        public void Stop() => IsRunning = false;
        
        public void SkipToEnd()
        {
            IsRunning = false;
            CurrentMinute = EndMinute;
            RaiseMinuteTick(Mathf.FloorToInt(CurrentMinute));
        }
        
        public void CompleteNow()
        {
            if (!IsRunning)
                return;
            CurrentMinute = EndMinute;
            RaiseMinuteTick(Mathf.FloorToInt(CurrentMinute));
            if (IsRunning)
                FinishWindow();
        }

        private void Update()
        {
            if (!IsRunning || _isScreenOpen)
                return;

            int previousWhole = Mathf.FloorToInt(CurrentMinute);
            CurrentMinute = Mathf.Min(CurrentMinute + Time.deltaTime * GameConfig.Clock.MinutesPerRealSecond, EndMinute);
            int currentWhole = Mathf.FloorToInt(CurrentMinute);
            
            for (var minute = previousWhole + 1; minute <= currentWhole && IsRunning; minute++)
            {
                RaiseMinuteTick(minute);
                if (minute % 60 == 0 && IsRunning)
                    RaiseHourMark(minute);
            }

            if (IsRunning && CurrentMinute >= EndMinute)
                FinishWindow();
        }

        private void FinishWindow()
        {
            IsRunning = false;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnClockWindowElapsed.Invoke();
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