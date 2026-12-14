using System.Collections.Generic;
using Hafaka.Customers;
using Hafaka.Items;
using UnityEditor;

namespace Hafaka.EditorTools
{
    public static class CustomerProfileChecks
    {
        public const string ModelProperty = "model";
        public const string StatusProperty = "status";
        public const string Level1Property = "level1Text";
        public const string Level2Property = "level2Text";
        public const string WantedItemsProperty = "wantedItems";

        public static CustomerStatus GetStatus(SerializedObject profile) =>
            (CustomerStatus)(profile.FindProperty(StatusProperty)?.enumValueIndex ?? 0);

        public static string Read(SerializedObject profile, string property) =>
            profile.FindProperty(property)?.stringValue ?? string.Empty;

        public static bool HasInvalidCharacters(SerializedObject profile) =>
            !CustomerTextRules.IsClean(Read(profile, DataCollectionDefinition.NameProperty)) ||
            !CustomerTextRules.IsClean(Read(profile, ModelProperty));

        public static List<string> FindProblems(SerializedObject profile)
        {
            var problems = new List<string>();
            CustomerStatus status = GetStatus(profile);

            CheckIdentifier(problems, "name", Read(profile, DataCollectionDefinition.NameProperty), "the file name is shown instead");
            CheckIdentifier(problems, "model", Read(profile, ModelProperty), "the player sees an empty model");
            CheckLevelText(problems, "Level 1", Read(profile, Level1Property), status);
            CheckLevelText(problems, "Level 2", Read(profile, Level2Property), status);
            CheckWantedItems(problems, profile.FindProperty(WantedItemsProperty), status);
            return problems;
        }

        private static void CheckIdentifier(List<string> problems, string field, string value, string whenEmpty)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                problems.Add($"No {field} yet – {whenEmpty}.");
                return;
            }
            if (!CustomerTextRules.IsClean(value))
                problems.Add($"The {field} has characters that aren't allowed – only {CustomerTextRules.AllowedDescription}.");
        }

        private static void CheckLevelText(List<string> problems, string level, string text, CustomerStatus status)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                problems.Add($"{level} text is empty – unlocking it shows \"Nothing more to learn.\"");
                return;
            }

            string unknown = CustomerTextRules.FindUnknownTag(text);
            if (unknown != null)
                problems.Add($"{level}: unknown tag {unknown} – use {CustomerTextRules.CodeWordTag} or {CustomerTextRules.ItemsTag} (lower case, no spaces).");

            if (status == CustomerStatus.Regular && text.Contains(CustomerTextRules.CodeWordTag))
                problems.Add($"{level}: Regular customers never say a code word – {CustomerTextRules.CodeWordTag} shows as \"{CustomerTextRules.NoCodeWord}\".");
        }

        private static void CheckWantedItems(List<string> problems, SerializedProperty items, CustomerStatus status)
        {
            if (items == null)
                return;
            bool wantsBanned = status.WantsBannedItems();

            for (var i = 0; i < items.arraySize; i++)
            {
                var item = items.GetArrayElementAtIndex(i).objectReferenceValue as ItemDefinition;
                if (!item)
                {
                    problems.Add($"Wanted item {i + 1} is empty – it's skipped.");
                    continue;
                }
                if (item.IsBanned != wantsBanned)
                    problems.Add($"{item.DisplayName} is {(item.IsBanned ? "banned" : "regular")}, but a {status} customer " +
                                 $"should want {(wantsBanned ? "banned" : "regular")} items.");
            }
        }
    }
}