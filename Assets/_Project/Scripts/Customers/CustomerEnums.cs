namespace Hafaka.Customers
{
    // NOTE: RegularBuyer and BannedSnitch snitch when they see a banned item; BannedBuyer never does.
    public enum CustomerIntent { RegularBuyer, BannedBuyer, BannedSnitch }

    public enum CustomerLeaveReason { Served, SentToNight, Dismissed }
}