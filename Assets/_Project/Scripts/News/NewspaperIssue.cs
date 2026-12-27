// One day's newspaper: which item was banned and which was unbanned that morning.
using Hafaka.Items;

namespace Hafaka.News
{
    public class NewspaperIssue
    {
        public NewspaperIssue(int day, ItemDefinition bannedItem, ItemDefinition unbannedItem)
        {
            Day = day;
            BannedItem = bannedItem;
            UnbannedItem = unbannedItem;
        }

        public int Day { get; }
        public ItemDefinition BannedItem { get; } // NOTE: Null = nothing banned.
        public ItemDefinition UnbannedItem { get; } // NOTE: Null = nothing unbanned.
        public bool HasChanges => BannedItem || UnbannedItem;
    }
}