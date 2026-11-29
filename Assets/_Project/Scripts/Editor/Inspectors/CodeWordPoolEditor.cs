// Inspector for the code word pool – shows the same readable word list as the Data Studio's Code Words tab.
using Hafaka.CodeWords;
using UnityEditor;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(CodeWordPool))]
    public class CodeWordPoolEditor : Editor
    {
        public override VisualElement CreateInspectorGUI() => new CodeWordListView((CodeWordPool)target);
    }
}