// Checks customer dialogue lines for tag mistakes and builds sample previews, so designers spot problems before playing.
using System.Text.RegularExpressions;
using UnityEditor;

namespace Hafaka.EditorTools
{
    public enum DialogueLineKind { Regular, Coded, Uncoded }

    public static class DialogueLineChecker
    {
        public const string ItemsToken = "{items}";
        public const string CodeWordToken = "{codeword}";

        // NOTE: Must match the serialized field names in CustomerBehaviour.
        public const string RegularLinesProperty = "regularRequestLines";
        public const string CodedLinesProperty = "codedRequestLines";
        public const string UncodedLinesProperty = "uncodedRequestLines";

        public static readonly DialogueLineKind[] AllKinds =
            { DialogueLineKind.Regular, DialogueLineKind.Coded, DialogueLineKind.Uncoded };

        private const string SampleItems = "Bread and Milk";
        private const string SampleCodeWord = "Pelican";
        private static readonly Regex TagPattern = new(@"\{[^{}]*\}");

        public static string GetPropertyName(DialogueLineKind kind) => kind switch
        {
            DialogueLineKind.Regular => RegularLinesProperty,
            DialogueLineKind.Coded => CodedLinesProperty,
            _ => UncodedLinesProperty
        };

        // NOTE: A plain-language problem with one line, or null if the line is fine.
        public static string FindProblem(string line, DialogueLineKind kind)
        {
            if (string.IsNullOrWhiteSpace(line))
                return "This line is empty.";

            foreach (Match match in TagPattern.Matches(line))
                if (match.Value != ItemsToken && match.Value != CodeWordToken)
                    return $"Unknown tag {match.Value} – use {ItemsToken} or {CodeWordToken} (lower case, no spaces).";

            bool hasCodeWord = line.Contains(CodeWordToken);
            if (kind == DialogueLineKind.Coded && !hasCodeWord)
                return $"Missing {CodeWordToken} – genuine buyers would never say the code word.";
            if (kind != DialogueLineKind.Coded && hasCodeWord)
                return $"{CodeWordToken} only works in 'WITH the code word' lines – here it would show up blank.";
            if (!line.Contains(ItemsToken))
                return $"No {ItemsToken} – the customer never says what they want.";
            return null;
        }

        // NOTE: Matches the game: {codeword} is only filled in for coded lines, otherwise it becomes blank.
        public static string Preview(string line, DialogueLineKind kind) =>
            (line ?? string.Empty).Replace(ItemsToken, SampleItems)
                                  .Replace(CodeWordToken, kind == DialogueLineKind.Coded ? SampleCodeWord : string.Empty);

        public static int CountProblems(SerializedObject behaviour)
        {
            int total = 0;
            foreach (var kind in AllKinds)
            {
                SerializedProperty lines = behaviour.FindProperty(GetPropertyName(kind));
                if (lines == null)
                    continue;
                for (var i = 0; i < lines.arraySize; i++)
                    if (FindProblem(lines.GetArrayElementAtIndex(i).stringValue, kind) != null)
                        total++;
            }
            return total;
        }
    }
}