// Runs the shift clock in real seconds, one window at a time (prep, then customer hours). Seconds count from the start
// of the shift, so the barometer can read the whole shift as one bar.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine;

namespace Hafaka.TimeSystem
{
    public class GameClock : MonoBehaviour
    {
        [SerializeField] private ActionTimeGate gate;

        public int Day { get; private set; }
        // NOTE: Real seconds since this shift began (prep included).
        public float CurrentSecond { get; private set; }
        public float EndSecond { get; private set; }
        // NOTE: True only while a window is counting towards its end.
        public bool IsRunning { get; private set; }

        private static bool IsHeldByScreen => GameConfig.Clock.FreezeWhileScreensOpen && ScreenStateTracker.TryGet(out var screens) && screens.IsAnyOpen;

        private void Awake()
        {
            if (!gate)
                Debug.LogError("[GameClock] Gate (ActionTimeGate) is not assigned – time won't stop in the pause menu.", this);
        }

        public void StartWindow(int day, float startSecond, float endSecond)
        {
            Day = day;
            CurrentSecond = startSecond;
            EndSecond = Mathf.Max(startSecond, endSecond);
            IsRunning = true;
        }

        public void Stop() => IsRunning = false;

        // NOTE: Jumps to the window's end WITHOUT raising OnClockWindowElapsed – the caller already ended its phase.
        public void SkipToEnd()
        {
            IsRunning = false;
            CurrentSecond = EndSecond;
        }

        // NOTE: Debug fast-forward – jumps to the end AND raises OnClockWindowElapsed, exactly as if time ran out.
        public void CompleteNow()
        {
            if (!IsRunning)
                return;
            CurrentSecond = EndSecond;
            FinishWindow();
        }

        // NOTE: deltaTime, not unscaledDeltaTime: Unity caps it, so coming back from alt-tab can't eat half a shift.
        private void Update()
        {
            if (!IsRunning || (gate && gate.IsFrozen) || IsHeldByScreen)
                return;
            CurrentSecond = Mathf.Min(CurrentSecond + Time.deltaTime, EndSecond);
            if (CurrentSecond >= EndSecond)
                FinishWindow();
        }

        private void FinishWindow()
        {
            IsRunning = false;
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnClockWindowElapsed.Invoke();
        }
    }
}