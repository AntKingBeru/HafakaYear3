using Hafaka.Customers;
using Hafaka.Items;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public abstract class SyncedCollectionEditor : Editor
    {
        protected abstract DataCollectionDefinition Definition { get; }

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            root.Add(new HelpBox(
                $"Filled automatically with every {Definition.SingularName} in {Definition.AssetFolder} (including subfolders). " +
                "Create, delete or move assets there – or use the Hafaka studios – and this list updates itself.",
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

    [CustomEditor(typeof(CustomerRoster))]
    public class CustomerRosterEditor : SyncedCollectionEditor
    {
        protected override DataCollectionDefinition Definition => DataCollectionRegistry.Customers;
    }
}