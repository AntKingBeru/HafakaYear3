// Creates random customers (Factory pattern): intent from an exact-ratio bag, wanted items, code word and dialogue.
using System;
using System.Collections.Generic;
using Hafaka.CodeWords;
using Hafaka.Core;
using Hafaka.Items;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Hafaka.Customers
{
    public class CustomerFactory
    {
        private readonly ItemCatalog _catalog;
        private readonly IReadOnlyList<CustomerBehaviour> _behaviours;
        private readonly CodeWordLedger _codeWords;
        private readonly ShuffleBag<bool> _wantsBannedBag; // NOTE: Exact regular/banned split per bag (rule 10).
        private readonly List<ItemDefinition> _itemBuffer = new();

        // NOTE: The bag is built once from config – changing the ratio mid-play needs a restart.
        public CustomerFactory(ItemCatalog catalog, IReadOnlyList<CustomerBehaviour> behaviours, CodeWordLedger codeWords)
        {
            _catalog = catalog;
            _behaviours = behaviours ?? Array.Empty<CustomerBehaviour>();
            _codeWords = codeWords;
            _wantsBannedBag = new ShuffleBag<bool>(BuildIntentBag());
        }

        // NOTE: Returns null (and logs) if the catalog can't supply any item.
        public CustomerData Create()
        {
            if (!_catalog)
            {
                Debug.LogError("[CustomerFactory] No item catalog assigned.");
                return null;
            }

            GameConfig.CustomerConfig config = GameConfig.Customers;
            bool wantsBanned = ResolveCategory(_wantsBannedBag.Next());
            CustomerIntent intent = !wantsBanned ? CustomerIntent.RegularBuyer
                : Random.value < config.SnitchShareOfBanned ? CustomerIntent.BannedSnitch
                : CustomerIntent.BannedBuyer;

            int min = Mathf.Min(config.MinWantedItems, config.MaxWantedItems);
            int max = Mathf.Max(config.MinWantedItems, config.MaxWantedItems);
            _catalog.PickRandom(wantsBanned, Random.Range(min, max + 1), _itemBuffer);
            if (_itemBuffer.Count == 0)
            {
                Debug.LogError("[CustomerFactory] Item catalog has no usable items.");
                return null;
            }

            string codeWord = PickCodeWord(intent, config);
            CustomerBehaviour behaviour = PickBehaviour();
            string line = CustomerDialogueBuilder.Build(behaviour, intent, _itemBuffer, codeWord);
            return new CustomerData(behaviour, intent, _itemBuffer, codeWord, line);
        }

        // NOTE: Falls back to the other category if the catalog has no items of the one drawn.
        private bool ResolveCategory(bool wantsBanned) => _catalog.HasAny(wantsBanned) ? wantsBanned : !wantsBanned;

        // NOTE: Genuine buyers say the current word; snitches say an old word or nothing (rule 16).
        private string PickCodeWord(CustomerIntent intent, GameConfig.CustomerConfig config)
        {
            if (!_codeWords)
                return null;
            if (intent == CustomerIntent.BannedBuyer)
                return _codeWords.CurrentWord;
            if (intent != CustomerIntent.BannedSnitch)
                return null;

            if (Random.value < config.SnitchUsesOldWordChance && _codeWords.TryGetRandomPreviousWord(out string oldWord))
                return oldWord;
            return null;
        }

        private CustomerBehaviour PickBehaviour() =>
            _behaviours.Count == 0 ? null : _behaviours[Random.Range(0, _behaviours.Count)];

        private static List<bool> BuildIntentBag()
        {
            GameConfig.CustomerConfig config = GameConfig.Customers;
            int size = Mathf.Max(2, config.IntentBagSize);
            int bannedCount = Mathf.RoundToInt(size * config.BannedCustomerShare);

            var bag = new List<bool>(size);
            for (var i = 0; i < size; i++)
                bag.Add(i < bannedCount);
            return bag;
        }
    }
}