// Text for the PC: what the idle monitor announces, the home page's status and the newspaper article.
using Hafaka.Core;
using Hafaka.News;
using Hafaka.Shifts;
using Hafaka.Economy;

namespace Hafaka.UI.Pc
{
    public static class PcTexts
    {
        // NOTE: Shown big on the monitor while nobody uses it – this is the player's notification.
        public static string Notice(DayPhase phase, bool isLastShift, RentLedger rent, NewsDesk news)
        {
            if (news.HasUnread)
                return "New: today's newspaper";
            if (rent.IsDue)
                return $"Rent due: {rent.Outstanding}";
            if (phase != DayPhase.AfterHours)
                return "No new messages";
            return isLastShift ? "Last shift done" : "Orders are open";
        }

        public static string Status(DayPhase phase, bool isLastShift, RentLedger rent, int balance)
        {
            if (rent.IsDue)
                return balance >= rent.Outstanding
                    ? $"Rent due: {rent.Outstanding}. Pay it to order new items."
                    : $"Rent due: {rent.Outstanding} - you can't afford it. No new items until it's paid.";
            if (isLastShift)
                return phase == DayPhase.AfterHours ? "That was the last shift. End the day." : "This is the last shift - no more orders.";
            return phase == DayPhase.AfterHours
                ? "Rent paid. Order items for tomorrow, then end the day."
                : "You can order items after the shift.";
        }

        public static string Article(NewspaperIssue issue)
        {
            var config = GameConfig.Newspaper;
            if (issue is not { HasChanges: true })
                return config.NoChangesLine;

            var banned = issue.BannedItem ? config.BannedLine.Replace("{item}", issue.BannedItem.DisplayName) : null;
            var unbanned = issue.UnbannedItem ? config.UnbannedLine.Replace("{item}", issue.UnbannedItem.DisplayName) : null;
            return banned != null && unbanned != null ? $"{banned}\n\n{unbanned}" : banned ?? unbanned;
        }
    }
}