using System.Collections.Generic;
using Hafaka.MiniGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class PatternRowPresenter : IAssetRowPresenter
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
            Label badge = DataStudioStyles.Badge("UNSOLVABLE", DataStudioStyles.BannedRed);
            badge.name = "badge";
            var info = new Label
            {
                name = "info",
                style =
                {
                    color = DataStudioStyles.Muted,
                    marginLeft = 6,
                    marginRight = 4
                }
            };

            row.Add(nameLabel);
            row.Add(badge);
            row.Add(info);
            return row;
        }

        // NOTE: Sets every label and the badge both ways – a recycled row may have shown another pattern.
        public void BindRow(VisualElement row, Object asset)
        {
            var pattern = asset as GridPattern;
            row.Q<Label>("name").text = pattern ? pattern.DisplayName : "(missing)";

            List<Vector2Int> solution = pattern ? GridPatternSolver.FindShortestPath(pattern) : null;
            DataStudioStyles.SetVisible(row.Q<Label>("badge"), pattern && solution == null);
            row.Q<Label>("info").text = !pattern ? string.Empty
                : solution != null ? $"{pattern.WallCount} borders · {solution.Count - 1} steps"
                : $"{pattern.WallCount} borders";
        }

        public string GetSearchText(Object asset) =>
            asset is GridPattern pattern ? $"{pattern.DisplayName} {asset.name}" : asset ? asset.name : string.Empty;
    }
}