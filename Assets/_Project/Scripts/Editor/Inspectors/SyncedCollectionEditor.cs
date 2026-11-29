// Read-only inspector for autofilled collections (Template Method): explains where the list comes from + "Sync now".
using Hafaka.Customers;
using Hafaka.Items;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public abstract class SyncedCollectionEditor : Editor
    {
        // NOTE: Each subclass says which collection it shows.
        protected abstract DataCollectionDefinition Definition { get; }

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            root.Add(new HelpBox(
                $"Filled automatically with every {Definition.SingularName} in {Definition.AssetFolder} (including subfolders). " +
                "Create, delete or move assets there – or use Hafaka → Data Studio – and this list updates itself.",
                HelpBoxMessageType.Info));

            var list = new PropertyField(serializedObject.FindProperty(Definition.CollectionListProperty));
            list.SetEnabled(false); // NOTE: Read-only – manual edits would be overwritten by the next sync anyway.
            root.Add(list);

            root.Add(new Button(() => DataCollectionSync.SyncAll(Definition)) { text = "Sync now" });
            return root;
        }
    }

    [CustomEditor(typeof(ItemCatalog))]
    public class ItemCatalogEditor : SyncedCollectionEditor
    {
        protected override DataCollectionDefinition Definition => DataCollectionRegistry.Items;
    }

    [CustomEditor(typeof(CustomerBehaviourLibrary))]
    public class CustomerBehaviourLibraryEditor : SyncedCollectionEditor
    {
        protected override DataCollectionDefinition Definition => DataCollectionRegistry.Behaviours;
    }
}