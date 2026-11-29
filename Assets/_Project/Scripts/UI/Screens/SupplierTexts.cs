// Text for the supplier screen: why an order was refused, and a short summary of this visit's order.
using System.Collections.Generic;
using System.Linq;
using Hafaka.Items;
using Hafaka.Supplier;

namespace Hafaka.UI.Screens
{
    public static class SupplierTexts
    {
        public static string Describe(OrderCheck check) => check switch
        {
            OrderCheck.SupplierNotHere => "The supplier has already left.",
            OrderCheck.InvalidOrder => "Pick at least one item.",
            OrderCheck.NoPrefab => "This item has no 3D object yet, so it can't be delivered.",
            OrderCheck.NotEnoughMoney => "Not enough money.",
            OrderCheck.NoRoomInBackroom => "Not enough room in the backroom.",
            _ => "Couldn't place the order." // NOTE: Ok only lands here if TryOrder still failed.
        };

        // NOTE: "Ordered: 2 x Soda, 1 x Chips (total 30)" – grouped in the order first bought.
        public static string OrderSummary(IReadOnlyList<ItemDefinition> order)
        {
            if (order == null || order.Count == 0)
                return "Nothing ordered yet.";

            var firstSeen = new List<ItemDefinition>();
            var counts = new Dictionary<ItemDefinition, int>();
            int totalCost = 0;

            foreach (ItemDefinition item in order)
            {
                if (!item)
                    continue;
                totalCost += item.Cost;
                if (counts.TryGetValue(item, out int count))
                    counts[item] = count + 1;
                else
                {
                    counts[item] = 1;
                    firstSeen.Add(item);
                }
            }

            var parts = new List<string>(firstSeen.Count);
            parts.AddRange(firstSeen.Select(item => $"{counts[item]} x {item.DisplayName}"));
            return $"Ordered: {string.Join(", ", parts)} (total {totalCost})";
        }
    }
}