using Hafaka.Interactions;
using Hafaka.Items;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class ItemModelSection : VisualElement
    {
        private const string SourceProperty = "modelSource";
        private const string PrefabProperty = "prefab";
        private const long RebuildDelayMs = 400;

        private readonly SerializedObject _item;
        private readonly PropertyField _primitiveField;
        private readonly PropertyField _modelField;
        private readonly AssetPreviewImage _preview;
        private readonly Label _status;
        private readonly Button _buildButton;
        private IVisualElementScheduledItem _pendingBuild;
        private string _lastResult;

        public ItemModelSection(SerializedObject item)
        {
            _item = item;
            SerializedProperty source = item.FindProperty(SourceProperty);

            Add(DataStudioStyles.SectionHeader("3D Object"));
            Add(new HelpBox("Pick a Unity shape to test with, or an imported model from the artists. " +
                            "The item's prefab is built for you and rebuilt whenever you change these settings.", HelpBoxMessageType.Info));
            Add(new PropertyField(source.FindPropertyRelative("kind"), "Source"));
            _primitiveField = new PropertyField(source.FindPropertyRelative("primitive"), "Shape");
            _modelField = new PropertyField(source.FindPropertyRelative("model"), "Model");
            Add(_primitiveField);
            Add(_modelField);
            Add(new PropertyField(source.FindPropertyRelative("size"), "Size (m)"));
            Add(new PropertyField(source.FindPropertyRelative("rotation"), "Rotation"));
            Add(new PropertyField(source.FindPropertyRelative("materialOverride"), "Material (optional)"));

            _preview = new AssetPreviewImage(128);
            Add(_preview);
            _status = DataStudioStyles.Note(string.Empty, DataStudioStyles.Muted);
            Add(_status);

            var buttons = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row
                }
            };
            _buildButton = new Button(BuildNow);
            buttons.Add(_buildButton);
            buttons.Add(new Button(PingPrefab) { text = "Show prefab" });
            Add(buttons);
            
            this.TrackPropertyValue(source, _ => OnSourceChanged());
            Refresh();
        }

        private ItemDefinition Item => _item.targetObject as ItemDefinition;

        private void OnSourceChanged()
        {
            Refresh();
            _pendingBuild?.Pause();
            _pendingBuild = schedule.Execute(BuildNow);
            _pendingBuild.ExecuteLater(RebuildDelayMs);
        }

        private void BuildNow()
        {
            _pendingBuild?.Pause();
            _item.Update();
            ItemDefinition item = Item;
            if (!item)
                return;

            if (ItemModelChecks.FindProblem(item.ModelSource) != null)
            {
                _lastResult = null;
                Refresh();
                return;
            }

            PickupItem built = ItemPrefabBuilder.Build(item);
            if (built)
            {
                _item.Update();
                _item.FindProperty(PrefabProperty).objectReferenceValue = built;
                _item.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(item);
            }

            _lastResult = built ? $"Built {built.name}." : "Couldn't build – see the Console.";
            Refresh();
        }

        private void Refresh()
        {
            _item.Update();
            ItemDefinition item = Item;
            if (!item)
                return;

            bool isPrimitive = item.ModelSource.Kind == ItemModelKind.Primitive;
            DataStudioStyles.SetVisible(_primitiveField, isPrimitive);
            DataStudioStyles.SetVisible(_modelField, !isPrimitive);

            PickupItem prefab = item.Prefab;
            bool isOwn = ItemPrefabBuilder.IsOwnGeneratedPrefab(item);
            _buildButton.text = isOwn ? "Rebuild now" : "Build";
            _preview.Show(prefab ? prefab.gameObject : null);

            string problem = ItemModelChecks.FindProblem(item.ModelSource);
            string status = problem != null ? $"⚠ {problem}"
                : !prefab ? "No 3D object yet – press Build."
                : isOwn ? $"Prefab: {prefab.name} (rebuilt automatically when you change the settings above)."
                : ItemPrefabBuilder.IsGenerated(prefab) ? $"Shared with another item ({prefab.name}) – press Build to give this item its own."
                : $"Using a hand-made prefab ({prefab.name}). Press Build to replace it with a generated one.";

            _status.text = string.IsNullOrEmpty(_lastResult) ? status : $"{status}\n{_lastResult}";
            _status.style.color = problem != null ? DataStudioStyles.WarningAmber : DataStudioStyles.Muted;
        }

        private void PingPrefab()
        {
            ItemDefinition item = Item;
            if (!item || item.Prefab == null)
                return;
            EditorGUIUtility.PingObject(item.Prefab.gameObject);
        }
    }
}