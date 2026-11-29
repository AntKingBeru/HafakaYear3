// The data folders the tools keep in sync: Items -> ItemCatalog, Behaviors -> CustomerBehaviourLibrary.
using System.Collections.Generic;
using Hafaka.Customers;
using Hafaka.Items;

namespace Hafaka.EditorTools
{
    public static class DataCollectionRegistry
    {
        public static readonly DataCollectionDefinition Items = new(
            "Items", "item", typeof(ItemDefinition), EditorDataPaths.ItemsFolder, "Item_",
            typeof(ItemCatalog), "items", EditorDataPaths.ItemCatalogPath);

        public static readonly DataCollectionDefinition Behaviours = new(
            "Customer Behaviours", "customer behaviour", typeof(CustomerBehaviour), EditorDataPaths.BehavioursFolder, "Behaviour_",
            typeof(CustomerBehaviourLibrary), "behaviours", EditorDataPaths.BehaviourLibraryPath);

        // NOTE: Add a definition here to auto-sync a new kind of data.
        public static readonly IReadOnlyList<DataCollectionDefinition> All = new[] { Items, Behaviours };
    }
}