using Hafaka.MiniGame;
using UnityEditor;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(GridPatternLibrary))]
    public class GridPatternLibraryEditor : SyncedCollectionEditor
    {
        protected override DataCollectionDefinition Definition => DataCollectionRegistry.Patterns;
    }
}