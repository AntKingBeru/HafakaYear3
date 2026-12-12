using UnityEngine;

namespace Hafaka.MiniGame
{
    public class CountdownTimer
    {
        public float Duration { get; private set; }
        public float Remaining { get; private set; }
        public bool IsRunning { get; private set; }

        public void Restart(float duration)
        {
            Duration = Mathf.Max(0.01f, duration);
            Remaining = Duration;
            IsRunning = true;
        }

        public void Stop() => IsRunning = false;

        public bool Tick(float deltaTime)
        {
            if (!IsRunning)
                return false;

            Remaining = Mathf.Max(0f, Remaining - deltaTime);
            if (Remaining > 0f)
                return false;
            
            IsRunning = false;
            
            return true;
        }
    }
}