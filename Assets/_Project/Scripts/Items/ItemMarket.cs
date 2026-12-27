// What's true about items TODAY: which are banned right now and which the player could have by now. Kept outside the item
// assets, because changing an asset during Play would save the change for good.
using System.Collections.Generic;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Items
{
    public static class ItemMarket
    {
        // NOTE: Only items the news changed; everything else follows its own "Banned Item" checkbox.
        private static readonly Dictionary<ItemDefinition, bool> BanChanges = new();

        public static int Day { get; private set; }

        public static void BeginDay(int day) => Day = day;

        public static void SetBanned(ItemDefinition item, bool isBanned)
        {
            if (item)
                BanChanges[item] = isBanned;
        }

        public static bool IsBanned(ItemDefinition item, bool startsBanned) =>
            BanChanges.GetValueOrDefault(item, startsBanned);

        // NOTE: Orders arrive the next morning, so an item sold from day 1 can be in the kiosk from day 2.
        // Pre-set items count from the day they're handed out. Customers only ask for items that pass this.
        public static bool CanPlayerHave(ItemDefinition item) =>
            item && (item.AvailableFromDay < Day || GameConfig.Shifts.WasPreset(item, Day));

        // NOTE: NewsDesk also calls this when the scene loads and unloads, so Restart begins with the original bans.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            BanChanges.Clear();
            Day = 0;
        }
    }
}