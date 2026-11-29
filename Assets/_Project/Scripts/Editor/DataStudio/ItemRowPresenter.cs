// Data Studio row for items: name (red when banned), a BANNED badge and the supplier cost.
using Hafaka.Items;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class ItemRowPresenter : IAssetRowPresenter
    {
        public VisualElement MakeRow()
        {
            var row = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    paddingLeft = 4
                }
            };

            var nameLabel = new Label
            {
                name = "name",
                style =
                {
                    flexGrow = 1
                }
            };
            Label badge = DataStudioStyles.Badge("BANNED", DataStudioStyles.BannedRed);
            badge.name = "badge";
            var costLabel = new Label
            {
                name = "cost",
                style =
                {
                    color = DataStudioStyles.Muted,
                    marginLeft = 6,
                    marginRight = 4
                }
            };

            row.Add(nameLabel);
            row.Add(badge);
            row.Add(costLabel);
            return row;
        }

        public void BindRow(VisualElement row, Object asset)
        {
            var item = asset as ItemDefinition;
            bool banned = item && item.IsBanned;

            var nameLabel = row.Q<Label>("name");
            nameLabel.text = item ? item.DisplayName : "(missing)";
            // NOTE: Always set the color both ways – a recycled red row may now show a regular item.
            nameLabel.style.color = banned ? new StyleColor(DataStudioStyles.BannedRed) : new StyleColor(StyleKeyword.Null);

            DataStudioStyles.SetVisible(row.Q<Label>("badge"), banned);
            row.Q<Label>("cost").text = item ? $"cost {item.Cost}" : string.Empty;
        }

        public string GetSearchText(Object asset) =>
            asset is ItemDefinition item ? $"{item.DisplayName} {asset.name}" : asset ? asset.name : string.Empty;
    }
}