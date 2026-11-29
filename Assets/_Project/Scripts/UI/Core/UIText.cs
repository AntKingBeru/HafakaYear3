using Hafaka.Interactions;

namespace Hafaka.UI
{
    public static class UIText
    {
        // NOTE: Falls back to the GameObject name for items placed in the scene without data.
        public static string ItemName(PickupItem item) =>
            !item ? "nothing" : item.Definition ? item.Definition.DisplayName : item.name;
    }
}