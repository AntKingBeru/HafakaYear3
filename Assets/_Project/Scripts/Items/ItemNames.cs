using System.Collections.Generic;
using System.Text;

namespace Hafaka.Items
{
    public static class ItemNames
    {
        public static string Join(IReadOnlyList<ItemDefinition> items)
        {
            if (items == null || items.Count == 0)
                return "nothing";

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