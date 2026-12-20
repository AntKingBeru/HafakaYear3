// The suspicion meter: starts at 50, moves with every review (kept between 0 and 100) and, once full, brings the
// inspector – game over.
using Hafaka.Core;
using Hafaka.Customers;
using UnityEngine;

namespace Hafaka.Reviews
{
    public class SuspicionMeter : MonoBehaviour
    {
        public int Value { get; private set; }
        // NOTE: True once the meter filled up. It never moves again after that.
        public bool IsFull { get; private set; }

        private void Awake() => Value = GameConfig.Suspicion.ClampedStart;

        // NOTE: Initial broadcast for the HUD meter.
        private void Start() => RaiseChanged();

        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnReviewReceived.AddListener(HandleReviewReceived);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnReviewReceived.RemoveListener(HandleReviewReceived);
        }

        // NOTE: Positive = more suspicious. Public for the debug cheats.
        public void Add(int points)
        {
            if (IsFull || points == 0)
                return;

            int max = GameConfig.Suspicion.MaxPoints;
            int previous = Value;
            Value = Mathf.Clamp(Value + points, 0, max);
            if (Value != previous)
                RaiseChanged();
            if (Value < max)
                return;

            IsFull = true; // NOTE: Before the event, so game over can never be raised twice.
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnGameOver.Invoke();
        }

        private void HandleReviewReceived(CustomerData customer, ReviewBreakdown review) => Add(review.Total);

        private void RaiseChanged()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSuspicionChanged.Invoke(Value);
        }
    }
}