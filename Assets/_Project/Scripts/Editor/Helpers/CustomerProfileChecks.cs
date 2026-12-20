// Plain-language problems with a customer, shared by the Customer Studio inspector and its list rows.
using System.Collections.Generic;
using Hafaka.Items;
using Hafaka.Customers;
using UnityEditor;

namespace Hafaka.EditorTools
{
    public static class CustomerProfileChecks
    {
        // NOTE: Must match CustomerProfile's serialized field names (the name uses DataCollectionDefinition.NameProperty).
        public const string ModelProperty = "model";
        public const string StatusProperty = "status";
        public const string GeneralLineProperty = "generalLine";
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

            CheckName(problems, Read(profile, DataCollectionDefinition.NameProperty));
            CheckCharacters(problems, "model", Read(profile, ModelProperty)); // NOTE: May be empty – it isn't shown in the game.
            CheckTaggedText(problems, "General line", Read(profile, GeneralLineProperty), status,
                            "the customer says nothing at the window");
            CheckTaggedText(problems, "Level 1 text", Read(profile, Level1Property), status,
                            "unlocking it shows \"Nothing more to learn.\"");
            CheckTaggedText(problems, "Level 2 text", Read(profile, Level2Property), status,
                            "unlocking it shows \"Nothing more to learn.\"");
            CheckWantedItems(problems, profile.FindProperty(WantedItemsProperty), status);
            return problems;
        }

        private static void CheckName(List<string> problems, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                problems.Add("No name yet – the file name is shown instead.");
                return;
            }
            CheckCharacters(problems, "name", value);
        }

        private static void CheckCharacters(List<string> problems, string field, string value)
        {
            if (!CustomerTextRules.IsClean(value))
                problems.Add($"The {field} has characters that aren't allowed – only {CustomerTextRules.AllowedDescription}.");
        }

        private static void CheckTaggedText(List<string> problems, string label, string text, CustomerStatus status, string whenEmpty)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                problems.Add($"{label} is empty – {whenEmpty}.");
                return;
            }

            string unknown = CustomerTextRules.FindUnknownTag(text);
            if (unknown != null)
                problems.Add($"{label}: unknown tag {unknown} – use {CustomerTextRules.CodeWordTag} or {CustomerTextRules.ItemsTag} (lower case, no spaces).");

            if (status == CustomerStatus.Regular && text.Contains(CustomerTextRules.CodeWordTag))
                problems.Add($"{label}: Regular customers never say a code word – {CustomerTextRules.CodeWordTag} shows as \"{CustomerTextRules.NoCodeWord}\".");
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