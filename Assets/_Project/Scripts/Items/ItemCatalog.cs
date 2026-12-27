// Every item in the game; used by the order menu and when deciding what customers want.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Items
{
    [CreateAssetMenu(menuName = "Hafaka/Item Catalog", fileName = "ItemCatalog")]
    public class ItemCatalog : ScriptableObject
    {
        [SerializeField] private List<ItemDefinition> items = new();

        private readonly List<ItemDefinition> _pool = new(); // NOTE: Scratch lists, not serialized.
        private readonly List<ItemDefinition> _available = new();

        public IReadOnlyList<ItemDefinition> Items => items;

        // NOTE: Is there an item of this kind that customers can ask for today?
        public bool HasAny(bool banned) => items.Any(item => CanAskFor(item, banned));

        // NOTE: Fills 'results' with 'count' items of one kind – all different while the catalog allows it.
        public void PickRandom(bool banned, int count, List<ItemDefinition> results)
        {
            results.Clear();
            _pool.Clear();
            foreach (var item in items.Where(item => CanAskFor(item, banned))) _pool.Add(item);
            if (_pool.Count == 0)
                return;

            _available.Clear();
            for (var i = 0; i < count; i++)
            {
                if (_available.Count == 0)
                    _available.AddRange(_pool);
                var index = Random.Range(0, _available.Count);
                results.Add(_available[index]);
                _available.RemoveAt(index);
            }
        }

        // NOTE: Today's ban, and only items the player could have by now.
        private static bool CanAskFor(ItemDefinition item, bool banned) =>
            ItemMarket.CanPlayerHave(item) && item.IsBanned == banned;
    }
}