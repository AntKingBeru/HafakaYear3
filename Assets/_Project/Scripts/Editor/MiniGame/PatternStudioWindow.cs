using UnityEditor;
using UnityEngine;

namespace Hafaka.EditorTools
{
    public class PatternStudioWindow : EditorWindow
    {
        [MenuItem("Hafaka/Pattern Studio")]
        public static void Open()
        {
            var window = GetWindow<PatternStudioWindow>("Pattern Studio");
            window.minSize = new Vector2(760, 520);
        }
        
        public void CreateGUI() =>
            rootVisualElement.Add(new DataAssetBrowser(DataCollectionRegistry.Patterns, new PatternRowPresenter()));
    }
}