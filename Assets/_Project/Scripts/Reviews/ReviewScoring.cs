// The review rules (pure functions): how many suspicion points a leaving customer's review is worth.
// Snitches reverse the item points, and any delivery to them counts against the player.
using Hafaka.Core;
using Hafaka.Customers;

namespace Hafaka.Reviews
{
    public static class ReviewScoring
    {
        // NOTE: Only call for reasons that get a review (everything but Skipped).
        public static ReviewBreakdown Score(CustomerData customer, CustomerLeaveReason reason, ReviewConfig config)
        {
            bool delivered = reason == CustomerLeaveReason.Served;
            bool snitch = customer is { IsSnitch: true };
            float waited = customer?.WaitSeconds ?? 0f;

            return new ReviewBreakdown(
                ItemPoints(delivered, snitch, config),
                TimePoints(delivered, snitch, waited, reason, config),
                reason == CustomerLeaveReason.HackFailed ? config.HackFailPoints : 0);
        }

        // NOTE: Snitches flip the sign – delivering raises suspicion, not delivering lowers it.
        private static int ItemPoints(bool delivered, bool snitch, ReviewConfig config)
        {
            int points = delivered ? config.DeliveredPoints : config.NotDeliveredPoints;
            return snitch ? -points : points;
        }

        // NOTE: Only deliveries and timeouts are timed – sending away or failing a hack adds no time points.
        private static int TimePoints(bool delivered, bool snitch, float waited, CustomerLeaveReason reason, ReviewConfig config)
        {
            if (reason == CustomerLeaveReason.TimedOut)
                return config.TimeoutPoints;
            if (!delivered)
                return 0;
            if (snitch)
                return config.SnitchServicePoints;
            return config.IsFastService(waited) ? config.FastServicePoints : config.SlowServicePoints;
        }
    }
}