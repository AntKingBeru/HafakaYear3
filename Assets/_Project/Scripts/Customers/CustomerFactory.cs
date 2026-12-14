using System.Collections.Generic;
using Hafaka.CodeWords;
using Hafaka.Core;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerFactory
    {
        private readonly ItemCatalog _catalog;
        private readonly CodeWordLedger _codeWords;
        private readonly NoRepeatDeck<CustomerProfile> _profiles;
        private readonly List<ItemDefinition> _itemBuffer = new();
        
        public CustomerFactory(ItemCatalog catalog, IEnumerable<CustomerProfile> profiles, CodeWordLedger codeWords)
        {
            _catalog = catalog;
            _codeWords = codeWords;
            _profiles = new NoRepeatDeck<CustomerProfile>(profiles);
        }
        
        public CustomerData Create()
        {
            CustomerProfile profile = _profiles.Draw();
            if (!profile)
            {
                Debug.LogError("[CustomerFactory] No customers – create some in Hafaka → Customer Studio.");
                return null;
            }

            if (!PickWantedItems(profile))
            {
                Debug.LogError($"[CustomerFactory] {profile.DisplayName} has nothing to want – the item catalog is empty.");
                return null;
            }

            return new CustomerData(profile, _itemBuffer, PickCodeWord(profile.Status));
        }
        
        private bool PickWantedItems(CustomerProfile profile)
        {
            _itemBuffer.Clear();
            foreach (var item in profile.WantedItems)
                if (item)
                    _itemBuffer.Add(item);
            if (_itemBuffer.Count > 0)
                return true;
            if (!_catalog)
                return false;

            bool banned = profile.Status.WantsBannedItems();
            if (!_catalog.HasAny(banned))
            {
                Debug.LogWarning($"[CustomerFactory] No {(banned ? "banned" : "regular")} items in the catalog – " +
                                 $"{profile.DisplayName} asks for the other kind.");
                banned = !banned;
            }

            GameConfig.CustomerConfig config = GameConfig.Customers;
            int min = Mathf.Min(config.MinWantedItems, config.MaxWantedItems);
            int max = Mathf.Max(config.MinWantedItems, config.MaxWantedItems);
            _catalog.PickRandom(banned, Random.Range(min, max + 1), _itemBuffer);
            return _itemBuffer.Count > 0;
        }
        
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