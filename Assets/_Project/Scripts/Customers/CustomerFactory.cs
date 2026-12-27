// Creates each visit (Factory pattern): the next written customer from a no-repeat deck, what they want this time
// and the code word they say.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Items;
using Hafaka.CodeWords;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerFactory
    {
        private readonly ItemCatalog _catalog;
        private readonly CodeWordLedger _codeWords;
        private readonly NoRepeatDeck<CustomerProfile> _profiles;
        private readonly List<ItemDefinition> _itemBuffer = new();

        // NOTE: The deck is built once – customers added in the editor during Play show up next Play.
        public CustomerFactory(ItemCatalog catalog, IEnumerable<CustomerProfile> profiles, CodeWordLedger codeWords)
        {
            _catalog = catalog;
            _codeWords = codeWords;
            _profiles = new NoRepeatDeck<CustomerProfile>(profiles);
        }

        // NOTE: Returns null (and logs) when there's no customer or nothing to want – the runner tries again later.
        public CustomerData Create()
        {
            var profile = _profiles.Draw();
            if (!profile)
            {
                Debug.LogError("[CustomerFactory] No customers – create some in Hafaka → Customer Studio.");
                return null;
            }

            if (!PickWantedItems(profile))
            {
                Debug.LogError($"[CustomerFactory] Nothing for {profile.DisplayName} to want – the player can't have any item yet. " +
                               "Add Preset Items to shift 1 (GameConfig → Shifts → Days).");
                return null;
            }

            return new CustomerData(profile, _itemBuffer, PickCodeWord(profile.Status));
        }

        // NOTE: The profile's own list if anything on it still makes sense today; otherwise random items of the kind its status
        // wants. If there are none of that kind, the other kind is used (with a warning) so the day never stalls.
        private bool PickWantedItems(CustomerProfile profile)
        {
            var banned = profile.Status.WantsBannedItems();

            _itemBuffer.Clear();
            foreach (var item in profile.WantedItems)
                if (ItemMarket.CanPlayerHave(item) && !ChangedKind(item, banned)) _itemBuffer.Add(item);
            if (_itemBuffer.Count > 0)
                return true;
            if (!_catalog)
                return false;

            if (!_catalog.HasAny(banned))
            {
                Debug.LogWarning($"[CustomerFactory] No {(banned ? "banned" : "regular")} item the player could have today – " +
                                 $"{profile.DisplayName} asks for the other kind.");
                banned = !banned;
            }

            var config = GameConfig.Customers;
            var min = Mathf.Min(config.MinWantedItems, config.MaxWantedItems);
            var max = Mathf.Max(config.MinWantedItems, config.MaxWantedItems);
            _catalog.PickRandom(banned, Random.Range(min, max + 1), _itemBuffer);
            return _itemBuffer.Count > 0;
        }

        // NOTE: The newspaper banned / unbanned it, and now it's the wrong kind for this customer. A mismatch the designer made
        // on purpose (never touched by the news) is left alone.
        private static bool ChangedKind(ItemDefinition item, bool wantsBanned) =>
            item.IsBanned != item.StartsBanned && item.IsBanned != wantsBanned;

        // NOTE: Banned buyers say today's word; snitches say an old word or nothing (rule 16); regulars say nothing.
        private string PickCodeWord(CustomerStatus status)
        {
            if (!_codeWords)
                return null;
            if (status == CustomerStatus.Banned)
                return _codeWords.CurrentWord;
            if (status != CustomerStatus.Snitch)
                return null;

            if (Random.value < GameConfig.Customers.SnitchUsesOldWordChance && _codeWords.TryGetRandomPreviousWord(out string oldWord))
                return oldWord;
            return null;
        }
    }
}