using System.Text;
using System.Collections.Generic;
using Hafaka.Items;

namespace Hafaka.Customers
{
    public static class CustomerDialogueBuilder
    {
        private const string FallbackRegular = "Hi, I'd like {items}, please.";
        private const string FallbackCoded = "{codeword}... I'm here for {items}.";
        private const string FallbackUncoded = "Psst. Got any {items}?";

        public static string Build(CustomerBehaviour behaviour, CustomerIntent intent,
            IReadOnlyList<ItemDefinition> items, string codeWord)
        {
            bool hasCodeWord = !string.IsNullOrEmpty(codeWord);
            string template = behaviour ? behaviour.GetRequestTemplate(intent, hasCodeWord) : null;

            if (string.IsNullOrEmpty(template))
                template = intent == CustomerIntent.RegularBuyer ? FallbackRegular
                    : hasCodeWord ? FallbackCoded
                    : FallbackUncoded;

            return template.Replace("{items}", JoinItemNames(items))
                .Replace("{codeword}", codeWord ?? string.Empty);
        }

        // NOTE: "a", "a and b", "a, b and c". Also used by the debug logger.
        public static string JoinItemNames(IReadOnlyList<ItemDefinition> items)
        {
            if (items == null || items.Count == 0)
                return "something";

            var builder = new StringBuilder();
            for (var i = 0; i < items.Count; i++)
            {
                if (i > 0)
                    builder.Append(i == items.Count - 1 ? " and " : ", ");
                builder.Append(items[i] ? items[i].DisplayName : "something");
            }
            return builder.ToString();
        }
    }
}