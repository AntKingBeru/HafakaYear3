namespace Hafaka.Customers
{
    // NOTE: Never shown to the player.
    // Regular – wants regular items, snitches if they see a banned item.
    // Banned  – genuine banned-item buyer, says today's code word, never snitches.
    // Snitch  – wants banned items, says an old code word or none, snitches if they see a banned item.
    public enum CustomerStatus { Regular, Banned, Snitch }
    
    public enum CustomerLeaveReason { Served, Dismissed }
    
    public static class CustomerStatusRules
    {
        public static bool WantsBannedItems(this CustomerStatus status) => status != CustomerStatus.Regular;

        public static bool CanSnitch(this CustomerStatus status) => status != CustomerStatus.Banned;
    }
}