// Customer Studio inspector: name and model, hidden status, the always-shown general line and the two texts hacking
// unlocks (with live previews), optional wanted items and setup warnings.
using System.Collections.Generic;
using Hafaka.Items;
using Hafaka.Customers;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(CustomerProfile))]
    public class CustomerProfileEditor : Editor
    {
        // NOTE: Sample code words for the preview – the game uses the real words of the day.
        private const string SampleTodayWord = "Pelican";
        private const string SampleOldWord = "Blue Moon";

        private Label _title;
        private Label _statusBadge;
        private Label _level0Preview;
        private Label _linePreview;
        private Label _level1Preview;
        private Label _level2Preview;
        private VisualElement _warnings;
        private Button _fixButton;

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            root.Add(BuildHeader());
            root.Add(new HelpBox($"Name and model may only use {CustomerTextRules.AllowedDescription}. " +
                                 "Anything else is removed when you press Enter or click away.", HelpBoxMessageType.Info));
            root.Add(IdField(DataCollectionDefinition.NameProperty, "Name", "Shown to the player in the conversation window."));
            root.Add(IdField(CustomerProfileChecks.ModelProperty, "Model", "For the team – not shown in the game right now."));
            root.Add(new PropertyField(serializedObject.FindProperty(CustomerProfileChecks.StatusProperty), "Status (hidden)")
                { tooltip = "Never shown to the player." });
            root.Add(new HelpBox(
                "Status is never shown to the player.\n" +
                "Regular – wants regular items, says no code word.\n" +
                "Banned – genuine buyer, says today's code word.\n" +
                "Snitch – wants banned items, says an old code word or none. Their reviews are reversed: delivering to them raises suspicion.",
                HelpBoxMessageType.None));

            root.Add(DataStudioStyles.SectionHeader("Level 0 – always shown"));
            _level0Preview = AddPreview(root);
            root.Add(new PropertyField(serializedObject.FindProperty(CustomerProfileChecks.GeneralLineProperty), "General Line")
                { tooltip = "What they say at the window." });
            _linePreview = AddPreview(root);

            root.Add(DataStudioStyles.SectionHeader("Level 1 – unlocked by passing hacking level 1"));
            root.Add(new PropertyField(serializedObject.FindProperty(CustomerProfileChecks.Level1Property), "Text"));
            _level1Preview = AddPreview(root);

            root.Add(DataStudioStyles.SectionHeader("Level 2 – unlocked by passing hacking level 2"));
            root.Add(new PropertyField(serializedObject.FindProperty(CustomerProfileChecks.Level2Property), "Text"));
            _level2Preview = AddPreview(root);

            root.Add(new HelpBox($"Tags for the general line and level texts: {CustomerTextRules.CodeWordTag} = the code word this " +
                                 $"customer says that day, {CustomerTextRules.ItemsTag} = what they asked for.", HelpBoxMessageType.Info));

            root.Add(DataStudioStyles.SectionHeader("Wanted items (optional)"));
            root.Add(new HelpBox("Leave empty for a random item of the right kind every visit.", HelpBoxMessageType.None));
            root.Add(new PropertyField(serializedObject.FindProperty(CustomerProfileChecks.WantedItemsProperty), "Items"));

            _warnings = new VisualElement();
            root.Add(_warnings);
            _fixButton = new Button(RemoveInvalidCharacters) { text = "Remove characters that aren't allowed" };
            root.Add(_fixButton);
            root.Add(new Button(RenameFileToMatch) { text = "Rename file to match name" });

            // NOTE: Redraws previews, badge and warnings on every change, Undo included.
            root.TrackSerializedObjectValue(serializedObject, _ => Refresh());
            Refresh();
            return root;
        }

        private VisualElement BuildHeader()
        {
            var header = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };
            _title = DataStudioStyles.Title(string.Empty);
            _statusBadge = DataStudioStyles.Badge(string.Empty, DataStudioStyles.Muted);
            header.Add(_title);
            header.Add(_statusBadge);
            return header;
        }

        // NOTE: Delayed – saves on Enter / click-away, so removing bad characters never fights the caret while typing.
        private static TextField IdField(string property, string label, string tooltip) =>
            new(label) { bindingPath = property, isDelayed = true, tooltip = tooltip };

        private static Label AddPreview(VisualElement root)
        {
            Label preview = DataStudioStyles.Note(string.Empty, DataStudioStyles.Muted);
            root.Add(preview);
            return preview;
        }

        private void Refresh()
        {
            serializedObject.Update();
            CustomerStatus status = CustomerProfileChecks.GetStatus(serializedObject);
            string cleanName = CustomerTextRules.Sanitize(CustomerProfileChecks.Read(serializedObject, DataCollectionDefinition.NameProperty));

            _title.text = cleanName.Length > 0 ? cleanName : target.name;
            _statusBadge.text = status.ToString().ToUpperInvariant();
            _statusBadge.style.backgroundColor = CustomerRowPresenter.StatusColor(status);

            string items = DescribeWantedItems(status);
            string codeWord = status switch
            {
                CustomerStatus.Banned => SampleTodayWord,
                CustomerStatus.Snitch => SampleOldWord, // NOTE: In the game a snitch may also say no word at all.
                _ => null
            };

            _level0Preview.text = $"{_title.text} · wants {items}";
            _linePreview.text = Preview(CustomerProfileChecks.Read(serializedObject, CustomerProfileChecks.GeneralLineProperty), codeWord, items);
            _level1Preview.text = Preview(CustomerProfileChecks.Read(serializedObject, CustomerProfileChecks.Level1Property), codeWord, items);
            _level2Preview.text = Preview(CustomerProfileChecks.Read(serializedObject, CustomerProfileChecks.Level2Property), codeWord, items);

            _warnings.Clear();
            foreach (var problem in CustomerProfileChecks.FindProblems(serializedObject))
                _warnings.Add(DataStudioStyles.Note($"⚠ {problem}", DataStudioStyles.WarningAmber));
            DataStudioStyles.SetVisible(_fixButton, CustomerProfileChecks.HasInvalidCharacters(serializedObject));
        }

        private static string Preview(string template, string codeWord, string items) =>
            string.IsNullOrWhiteSpace(template)
                ? "Preview: (empty)"
                : $"Preview: \"{CustomerTextRules.FillTags(template, codeWord, items)}\"";

        private string DescribeWantedItems(CustomerStatus status)
        {
            var names = new List<string>();
            SerializedProperty list = serializedObject.FindProperty(CustomerProfileChecks.WantedItemsProperty);
            if (list != null)
                for (var i = 0; i < list.arraySize; i++)
                    if (list.GetArrayElementAtIndex(i).objectReferenceValue is ItemDefinition item) names.Add(item.DisplayName);

            if (names.Count > 0)
                return string.Join(", ", names);
            return status.WantsBannedItems() ? "a random banned item" : "a random regular item";
        }

        private void RemoveInvalidCharacters()
        {
            serializedObject.Update();
            foreach (var propertyName in new[] { DataCollectionDefinition.NameProperty, CustomerProfileChecks.ModelProperty })
            {
                SerializedProperty property = serializedObject.FindProperty(propertyName);
                if (property != null)
                    property.stringValue = CustomerTextRules.Sanitize(property.stringValue);
            }
            serializedObject.ApplyModifiedProperties(); // NOTE: Records Undo.
            Refresh();
        }

        private void RenameFileToMatch()
        {
            serializedObject.Update();
            DataAssetFactory.RenameToMatch(target, DataCollectionRegistry.Customers.AssetNamePrefix,
                CustomerTextRules.Sanitize(CustomerProfileChecks.Read(serializedObject, DataCollectionDefinition.NameProperty)));
        }
    }
}