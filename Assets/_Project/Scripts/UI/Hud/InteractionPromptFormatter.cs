// Turns whatever the player is targeting into prompt text. Kept in the UI layer so gameplay classes hold no display strings.
using Hafaka.Customers;
using Hafaka.Interactions;
using Hafaka.Items;
using Hafaka.Storage;

namespace Hafaka.UI.Hud
{
    public static class InteractionPromptFormatter
    {
        // NOTE: Add a case here when a new Interactable type is created.
        public static InteractionPromptInfo Describe(Interactable target, ItemHolder holder) => target switch
        {
            PickupItem item => DescribeItem(item, holder),
            PlacementSpot spot => DescribeSpot(spot, holder),
            StorageCover cover => new InteractionPromptInfo("Hidden compartment", null, cover.IsOpen ? "Close" : "Open"),
            CustomerInteractable => new InteractionPromptInfo("Customer", null, "Talk"),
            _ => new InteractionPromptInfo(target.name, null, "Use")
        };

        // NOTE: Rule 20 – name and sale value. Holding something means LMB swaps.
        private static InteractionPromptInfo DescribeItem(PickupItem item, ItemHolder holder)
        {
            string action = holder.IsHolding ? $"Swap with {UIText.ItemName(holder.CurrentItem)}" : "Pick up";

            ItemDefinition definition = item.Definition;
            if (!definition)
                return new InteractionPromptInfo(item.name, "No item data", action);

            string detail = definition.IsBanned
                ? $"Sells for {definition.SaleValue} | BANNED"
                : $"Sells for {definition.SaleValue}";
            return new InteractionPromptInfo(definition.DisplayName, detail, action, definition.IsBanned);
        }

        private static InteractionPromptInfo DescribeSpot(PlacementSpot spot, ItemHolder holder)
        {
            string detail = spot.Capacity > 1 ? $"{spot.Capacity - spot.FreeSlots}/{spot.Capacity} used" : null;
            if (!spot.IsVisibleToCustomers)
                detail = detail == null ? "Hidden from customers" : $"{detail} | hidden from customers";

            return new InteractionPromptInfo(SpotName(spot.Kind), detail, $"Place {UIText.ItemName(holder.CurrentItem)}");
        }

        private static string SpotName(SpotKind kind) => kind switch
        {
            SpotKind.Display => "Display shelf",
            SpotKind.Register => "Register",
            SpotKind.FakeWall => "Fake wall",
            SpotKind.Trapdoor => "Trapdoor",
            SpotKind.UnderCounter => "Under the counter",
            SpotKind.Backroom => "Backroom shelf",
            _ => kind.ToString()
        };
    }
}