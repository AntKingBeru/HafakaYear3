// Shared customer types: a customer's hidden status (and what it means), and why they left the window.
namespace Hafaka.Customers
{
    // NOTE: Never shown to the player.
    // Regular – wants regular items, says no code word.
    // Banned – genuine banned-item buyer, says today's code word.
    // Snitch – wants banned items, says an old code word or none. Their reviews are reversed (see ReviewScoring).
    public enum CustomerStatus { Regular, Banned, Snitch }

    // NOTE: Every reason except Skipped produces a review.
    public enum CustomerLeaveReason
    {
        Served, // NOTE: Bought everything they wanted.
        Dismissed, // NOTE: Sent away by the player.
        TimedOut, // NOTE: Patience ran out (GameConfig → Reviews → Patience Seconds).
        HackFailed, // NOTE: The player failed a hacking level.
        Skipped // NOTE: Removed by the skip cheat – no review.
    }

    public static class CustomerStatusRules
    {
        // NOTE: Banned buyers and snitches both ask for banned items.
        public static bool WantsBannedItems(this CustomerStatus status) => status != CustomerStatus.Regular;
    }
}