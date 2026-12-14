using Hafaka.Customers;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class CustomerRowPresenter : IAssetRowPresenter
    {
        public static Color StatusColor(CustomerStatus status) => status switch
        {
            CustomerStatus.Banned => DataStudioStyles.BannedRed,
            CustomerStatus.Snitch => DataStudioStyles.WarningAmber,
            _ => DataStudioStyles.Muted
        };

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
            var modelLabel = new Label
            {
                name = "model",
                style =
                {
                    color = DataStudioStyles.Muted,
                    marginLeft = 6
                }
            };
            Label status = DataStudioStyles.Badge(string.Empty, DataStudioStyles.Muted);
            status.name = "status";
            Label issues = DataStudioStyles.Badge(string.Empty, DataStudioStyles.WarningAmber);
            issues.name = "issues";
            issues.style.marginRight = 4;

            row.Add(nameLabel);
            row.Add(modelLabel);
            row.Add(status);
            row.Add(issues);
            return row;
        }
        
        public void BindRow(VisualElement row, Object asset)
        {
            var profile = asset as CustomerProfile;
            var status = row.Q<Label>("status");
            var issues = row.Q<Label>("issues");

            if (!profile)
            {
                row.Q<Label>("name").text = "(missing)";
                row.Q<Label>("model").text = string.Empty;
                DataStudioStyles.SetVisible(status, false);
                DataStudioStyles.SetVisible(issues, false);
                return;
            }

            row.Q<Label>("name").text = profile.DisplayName;
            row.Q<Label>("model").text = profile.Model;

            status.text = profile.Status.ToString().ToUpperInvariant();
            status.style.backgroundColor = StatusColor(profile.Status);
            DataStudioStyles.SetVisible(status, true);

            using var serialized = new SerializedObject(profile);
            int count = CustomerProfileChecks.FindProblems(serialized).Count;
            issues.text = count == 1 ? "1 issue" : $"{count} issues";
            DataStudioStyles.SetVisible(issues, count > 0);
        }

        public string GetSearchText(Object asset) =>
            asset is CustomerProfile profile ? $"{profile.DisplayName} {profile.Model} {asset.name}"
                                             : asset ? asset.name : string.Empty;
    }
}