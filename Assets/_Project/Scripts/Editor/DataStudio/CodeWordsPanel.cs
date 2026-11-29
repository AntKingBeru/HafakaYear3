// Data Studio tab for the code word pool: creates the pool if it's missing, otherwise shows its word list.
using Hafaka.CodeWords;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class CodeWordsPanel : VisualElement
    {
        public CodeWordsPanel()
        {
            style.flexGrow = 1;
            style.paddingLeft = 8;
            style.paddingRight = 8;
            style.paddingTop = 6;
            Rebuild();
        }

        private void Rebuild()
        {
            Clear();
            CodeWordPool pool = FindPool();

            if (!pool)
            {
                Add(new HelpBox("There's no code word pool yet.", HelpBoxMessageType.Warning));
                Add(new Button(() =>
                {
                    DataAssetFactory.CreateAt(typeof(CodeWordPool), EditorDataPaths.CodeWordPoolPath);
                    Rebuild();
                }) { text = "Create code word pool" });
                return;
            }

            // NOTE: InspectorElement uses CodeWordPoolEditor, so this shows the readable CodeWordListView.
            var scroll = new ScrollView
            {
                style =
                {
                    flexGrow = 1
                }
            };
            scroll.Add(new InspectorElement(pool));
            Add(scroll);
        }

        private static CodeWordPool FindPool()
        {
            string[] guids = AssetDatabase.FindAssets("t:CodeWordPool");
            return guids.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<CodeWordPool>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}