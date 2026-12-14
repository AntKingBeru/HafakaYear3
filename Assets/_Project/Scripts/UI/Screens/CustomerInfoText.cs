using Hafaka.Customers;
using Hafaka.Items;
using Hafaka.MiniGame;

namespace Hafaka.UI.Screens
{
    public static class CustomerInfoText
    {
        public const string LockedText = "Locked";
        public const string EmptyText = "Nothing more to learn.";

        public static string Model(CustomerData customer) =>
            string.IsNullOrEmpty(customer.Model) ? "Model: -" : $"Model: {customer.Model}";

        public static string StillWants(CustomerData customer) => $"Wants: {ItemNames.Join(customer.WantedItems)}";

        public static bool IsUnlocked(CustomerData customer, RevealTier level) =>
            customer.RevealedTier.HasValue && customer.RevealedTier.Value >= level;
        
        public static string LevelText(CustomerData customer, RevealTier level)
        {
            if (!IsUnlocked(customer, level))
                return null;

            string template = level == RevealTier.Level2 ? customer.Profile.Level2Text : customer.Profile.Level1Text;
            if (string.IsNullOrWhiteSpace(template))
                return EmptyText;
            return CustomerTextRules.FillTags(template, customer.SpokenCodeWord, ItemNames.Join(customer.RequestedItems));
        }
    }
}