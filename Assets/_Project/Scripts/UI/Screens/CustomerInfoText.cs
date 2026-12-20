// Display text for what the player knows about a customer: requested product, general line, and each level's text once unlocked.
using Hafaka.Items;
using Hafaka.MiniGame;
using Hafaka.Customers;

namespace Hafaka.UI.Screens
{
    public static class CustomerInfoText
    {
        public const string LockedText = "Locked – hack to unlock";
        public const string EmptyText = "Nothing more to learn.";
        public const string SilentText = "(says nothing)";

        // NOTE: What's still wanted – shrinks with each sale.
        public static string Product(CustomerData customer) => $"Wants: {ItemNames.Join(customer.WantedItems)}";

        public static string GeneralLine(CustomerData customer)
        {
            string line = customer.Profile.GeneralLine;
            return string.IsNullOrWhiteSpace(line) ? SilentText : $"\"{FillTags(customer, line)}\"";
        }

        public static bool IsUnlocked(CustomerData customer, RevealTier level) => customer.UnlockedLevel >= level;

        // NOTE: The level's text with tags filled in – or null while it's still locked.
        public static string LevelText(CustomerData customer, RevealTier level)
        {
            if (level == RevealTier.None || !IsUnlocked(customer, level))
                return null;
            string template = level == RevealTier.Level2 ? customer.Profile.Level2Text : customer.Profile.Level1Text;
            return string.IsNullOrWhiteSpace(template) ? EmptyText : FillTags(customer, template);
        }

        // NOTE: {items} = what they asked for on arrival, so the text stays true after a partial sale.
        private static string FillTags(CustomerData customer, string template) =>
            CustomerTextRules.FillTags(template, customer.SpokenCodeWord, ItemNames.Join(customer.RequestedItems));
    }
}