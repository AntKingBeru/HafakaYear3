// Data Studio row for customer behaviors: name, line counts per kind and an issue badge when lines have mistakes.
using Hafaka.Customers;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class BehaviourRowPresenter : IAssetRowPresenter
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
            Label badge = DataStudioStyles.Badge(string.Empty, DataStudioStyles.WarningAmber);
            badge.name = "badge";
            var counts = new Label
            {
                name = "counts", tooltip = "Lines: regular / with code word / without code word",
                style =
                {
                    color = DataStudioStyles.Muted,
                    marginLeft = 6,
                    marginRight = 4
                }
            };

            row.Add(nameLabel);
            row.Add(badge);
            row.Add(counts);
            return row;
        }

        public void BindRow(VisualElement row, Object asset)
        {
            var behaviour = asset as CustomerBehaviour;
            var badge = row.Q<Label>("badge");
            var counts = row.Q<Label>("counts");
            row.Q<Label>("name").text = behaviour ? behaviour.DisplayName : "(missing)";

            if (!behaviour)
            {
                counts.text = string.Empty;
                DataStudioStyles.SetVisible(badge, false);
                return;
            }

            using var serialized = new SerializedObject(behaviour);
            counts.text = $"{CountLines(serialized, DialogueLineKind.Regular)} / " +
                          $"{CountLines(serialized, DialogueLineKind.Coded)} / " +
                          $"{CountLines(serialized, DialogueLineKind.Uncoded)}";

            int problems = DialogueLineChecker.CountProblems(serialized);
            badge.text = problems == 1 ? "1 issue" : $"{problems} issues";
            DataStudioStyles.SetVisible(badge, problems > 0);
        }

        public string GetSearchText(Object asset) =>
            asset is CustomerBehaviour behaviour ? $"{behaviour.DisplayName} {asset.name}" : asset ? asset.name : string.Empty;

        private static int CountLines(SerializedObject serialized, DialogueLineKind kind) =>
            serialized.FindProperty(DialogueLineChecker.GetPropertyName(kind))?.arraySize ?? 0;
    }
}