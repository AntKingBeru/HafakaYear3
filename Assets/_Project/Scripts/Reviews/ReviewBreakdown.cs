// One customer's review, split into its three parts. Negative = good for the player, positive = suspicious.
namespace Hafaka.Reviews
{
    public readonly struct ReviewBreakdown
    {
        public readonly int ItemPoints; // NOTE: Delivered or not (reversed for snitches).
        public readonly int TimePoints; // NOTE: Fast / slow service, the snitch delivery penalty, or the timeout penalty.
        public readonly int HackPoints; // NOTE: Failed hacking level.

        public ReviewBreakdown(int itemPoints, int timePoints, int hackPoints)
        {
            ItemPoints = itemPoints;
            TimePoints = timePoints;
            HackPoints = hackPoints;
        }

        public int Total => ItemPoints + TimePoints + HackPoints;

        // NOTE: For logs, e.g. "item -15, time -5, hack 0 = -20".
        public override string ToString() =>
            $"item {ItemPoints:+0;-0;0}, time {TimePoints:+0;-0;0}, hack {HackPoints:+0;-0;0} = {Total:+0;-0;0}";
    }
}