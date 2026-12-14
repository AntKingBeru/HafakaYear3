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

        public static readonly DataCollectionDefinition Customers = new(
            "Customers", "customer", typeof(CustomerProfile), EditorDataPaths.CustomersFolder, "Customer_",
            typeof(CustomerRoster), "profiles", EditorDataPaths.CustomerRosterPath);

        public static readonly DataCollectionDefinition Patterns = new(
            "Grid Patterns", "grid pattern", typeof(GridPattern), EditorDataPaths.PatternsFolder, "Pattern_",
            typeof(GridPatternLibrary), "patterns", EditorDataPaths.PatternLibraryPath);
        
        public static readonly IReadOnlyList<DataCollectionDefinition> All = new[] { Items, Customers, Patterns };
    }
}