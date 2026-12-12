// Editor-only folders and asset paths used by the data tools (GameConfig is a scene object, so editor tools can't read it).
namespace Hafaka.EditorTools
{
    public static class EditorDataPaths
    {
        public const string DataRoot = "Assets/_Project/Data";

        // NOTE: Every ItemDefinition in here (and subfolders) is added to the ItemCatalog automatically.
        public const string ItemsFolder = DataRoot + "/Items";
        public const string ItemCatalogPath = DataRoot + "/ItemCatalog.asset";

        // NOTE: Every CustomerBehaviour in here (and subfolders) is added to the library automatically.
        public const string BehavioursFolder = DataRoot + "/Customers/Behaviours";
        public const string BehaviourLibraryPath = DataRoot + "/Customers/CustomerBehaviourLibrary.asset";

        public const string CodeWordPoolPath = DataRoot + "/CodeWords/CodeWordPool.asset";
        
        public const string PatternsFolder = DataRoot + "/MiniGame/Patterns";
        public const string PatternLibraryPath = DataRoot + "/MiniGame/GridPatternLibrary.asset";
    }
}