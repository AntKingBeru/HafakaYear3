// Designer-friendly item inspector: big name header (red + BANNED badge when banned), live sale price and setup warnings.
using Hafaka.Core;
using Hafaka.Items;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(ItemDefinition))]
    public class ItemDefinitionEditor : Editor
    {
        private Label _title;
        private Label _bannedBadge;
        private Label _saleValue;
        private VisualElement _warnings;

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();

            var header = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };
            _title = DataStudioStyles.Title(string.Empty);
            _bannedBadge = DataStudioStyles.Badge("BANNED", DataStudioStyles.BannedRed);
            header.Add(_title);
            header.Add(_bannedBadge);
            root.Add(header);

            root.Add(Field(DataCollectionDefinition.NameProperty, "Name", "What the player sees in the pop-up and what customers ask for."));
            root.Add(Field("cost", "Supplier Cost", "What the player pays the supplier for one of these."));
            root.Add(Field("isBanned", "Banned Item", "Banned items sell for more, but customers who see them may snitch."));
            _saleValue = DataStudioStyles.Note(string.Empty, DataStudioStyles.Muted);
            root.Add(_saleValue);
            root.Add(Field("prefab", "3D Object (Prefab)", "The object spawned in the kiosk. It needs a PickupItem component."));

            _warnings = new VisualElement();
            root.Add(_warnings);
            root.Add(new Button(RenameFileToMatch) { text = "Rename file to match name" });

            // NOTE: Re-draws the header, price and warnings on every change, so designers see results immediately.
            root.TrackSerializedObjectValue(serializedObject, _ => Refresh());
            Refresh();
            return root;
        }

        private PropertyField Field(string property, string label, string tooltip) =>
            new(serializedObject.FindProperty(property), label) { tooltip = tooltip };

        private void Refresh()
        {
            serializedObject.Update();
            string shownName = serializedObject.FindProperty(DataCollectionDefinition.NameProperty).stringValue;
            int cost = serializedObject.FindProperty("cost").intValue;
            bool banned = serializedObject.FindProperty("isBanned").boolValue;
            bool hasPrefab = serializedObject.FindProperty("prefab").objectReferenceValue;

            _title.text = string.IsNullOrWhiteSpace(shownName) ? target.name : shownName;
            _title.style.color = banned ? new StyleColor(DataStudioStyles.BannedRed) : new StyleColor(StyleKeyword.Null);
            DataStudioStyles.SetVisible(_bannedBadge, banned);

            GameConfig.EconomyConfig economy = EconomyPreview.Get(out bool fromScene);
            float multiplier = banned ? economy.BannedSaleMultiplier : economy.RegularSaleMultiplier;
            _saleValue.text = $"Sells for {economy.GetSaleValue(cost, banned)}  (cost × {multiplier})" +
                              (fromScene ? string.Empty : "  – default prices: no GameConfig in the open scene");

            _warnings.Clear();
            if (string.IsNullOrWhiteSpace(shownName))
                AddWarning("No name yet – the file name will be shown instead.");
            if (cost <= 0)
                AddWarning("Cost is 0 – the item is free and sells for nothing.");
            if (!hasPrefab)
                AddWarning("No 3D object yet – it can't be delivered to the kiosk until one is set.");
        }

        private void AddWarning(string text) =>
            _warnings.Add(DataStudioStyles.Note($"⚠ {text}", DataStudioStyles.WarningAmber));

        private void RenameFileToMatch()
        {
            serializedObject.Update();
            DataAssetFactory.RenameToMatch(target, DataCollectionRegistry.Items.AssetNamePrefix,
                serializedObject.FindProperty(DataCollectionDefinition.NameProperty).stringValue);
        }
    }
}