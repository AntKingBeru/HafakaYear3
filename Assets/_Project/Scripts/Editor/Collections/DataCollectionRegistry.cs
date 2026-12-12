// The data folders the tools keep in sync: Items -> ItemCatalog, Behaviors -> CustomerBehaviourLibrary.
using System.Collections.Generic;
using Hafaka.Customers;
using Hafaka.Items;
using Hafaka.MiniGame;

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

        public static readonly DataCollectionDefinition Patterns = new(
            "Grid Patterns", "grid pattern", typeof(GridPattern), EditorDataPaths.PatternsFolder, "Pattern_",
            typeof(GridPatternLibrary), "patterns", EditorDataPaths.PatternLibraryPath);
        
        public static readonly IReadOnlyList<DataCollectionDefinition> All = new[] { Items, Behaviours, Patterns };
    }
}