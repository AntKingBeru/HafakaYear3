namespace Hafaka.Customers
{
    // NOTE: RegularBuyer and BannedSnitch snitch when they see a banned item; BannedBuyer never does.
    public enum CustomerIntent { RegularBuyer, BannedBuyer, BannedSnitch }

    // NOTE: Dismissed = sent away by the player (or by the skip cheat).
    public enum CustomerLeaveReason { Served, Dismissed }
}