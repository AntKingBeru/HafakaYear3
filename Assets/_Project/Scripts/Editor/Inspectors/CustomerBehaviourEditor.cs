// Designer-friendly behavior inspector: guided dialogue sections with a live preview and a warning for each line.
using Hafaka.Customers;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(CustomerBehaviour))]
    public class CustomerBehaviourEditor : Editor
    {
        private Label _title;
        // NOTE: One preview/warning list per dialogue kind, indexed by DialogueLineKind.
        private readonly VisualElement[] _reports = new VisualElement[3];

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            _title = DataStudioStyles.Title(string.Empty);
            root.Add(_title);
            root.Add(new PropertyField(serializedObject.FindProperty(DataCollectionDefinition.NameProperty), "Personality Name"));

            AddSection(root, DialogueLineKind.Regular, "Asking for regular items",
                "Lines a customer says when they want normal items. Put {items} where the item names should go.");
            AddSection(root, DialogueLineKind.Coded, "Asking for banned items – WITH the code word",
                "Said by genuine buyers (with today's word) and by snitches who use an OLD word. Must contain {codeword}, and should contain {items}.");
            AddSection(root, DialogueLineKind.Uncoded, "Asking for banned items – WITHOUT a code word",
                "Said by snitches who don't know any word. Don't use {codeword} here.");

            root.TrackSerializedObjectValue(serializedObject, _ => Refresh());
            Refresh();
            return root;
        }

        private void AddSection(VisualElement root, DialogueLineKind kind, string header, string help)
        {
            root.Add(DataStudioStyles.SectionHeader(header));
            root.Add(new HelpBox(help, HelpBoxMessageType.Info));
            root.Add(new PropertyField(serializedObject.FindProperty(DialogueLineChecker.GetPropertyName(kind)), "Lines"));

            var report = new VisualElement
            {
                style =
                {
                    marginLeft = 4
                }
            };
            _reports[(int)kind] = report;
            root.Add(report);
        }

        // NOTE: Rebuilds the title and every line's preview/warning whenever anything on the asset changes.
        private void Refresh()
        {
            serializedObject.Update();
            string shownName = serializedObject.FindProperty(DataCollectionDefinition.NameProperty).stringValue;
            _title.text = string.IsNullOrWhiteSpace(shownName) ? target.name : shownName;

            foreach (var kind in DialogueLineChecker.AllKinds)
                FillReport(kind);
        }

        private void FillReport(DialogueLineKind kind)
        {
            VisualElement report = _reports[(int)kind];
            report.Clear();

            SerializedProperty lines = serializedObject.FindProperty(DialogueLineChecker.GetPropertyName(kind));
            if (lines.arraySize == 0)
            {
                report.Add(DataStudioStyles.Note("No lines yet – the game will use a default line.", DataStudioStyles.Muted));
                return;
            }

            for (var i = 0; i < lines.arraySize; i++)
            {
                string line = lines.GetArrayElementAtIndex(i).stringValue;
                report.Add(DataStudioStyles.Note($"{i + 1}. \"{DialogueLineChecker.Preview(line, kind)}\"", DataStudioStyles.Muted));

                string problem = DialogueLineChecker.FindProblem(line, kind);
                if (problem != null)
                    report.Add(DataStudioStyles.Note($"    ⚠ {problem}", DataStudioStyles.WarningAmber));
            }
        }
    }
}