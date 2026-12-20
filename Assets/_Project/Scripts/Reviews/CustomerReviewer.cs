// Writes a review whenever a customer leaves (the skip cheat excepted) and announces it. The player never sees the review,
// only its effect on the suspicion meter.
using Hafaka.Core;
using Hafaka.Customers;
using UnityEngine;

namespace Hafaka.Reviews
{
    public class CustomerReviewer : MonoBehaviour
    {
        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
        }

        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (customer == null || reason == CustomerLeaveReason.Skipped)
                return;

            ReviewBreakdown review = ReviewScoring.Score(customer, reason, GameConfig.Reviews);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnReviewReceived.Invoke(customer, review);
        }
    }
}