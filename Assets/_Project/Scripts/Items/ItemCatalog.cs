// Every item in the game; used by the supplier and when deciding what customers want.
using System.Collections.Generic;
using System.Linq;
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

        public bool HasAny(bool banned) =>
            items.Any(item => item && item.IsBanned == banned);

        // NOTE: Fills 'results' with 'count' items of one kind – all different while the catalog allows it.
        public void PickRandom(bool banned, int count, List<ItemDefinition> results)
        {
            results.Clear();
            _pool.Clear();
            foreach (var item in items.Where(item => item && item.IsBanned == banned))
                _pool.Add(item);
            if (_pool.Count == 0)
                return;

            _available.Clear();
            for (var i = 0; i < count; i++)
            {
                if (_available.Count == 0)
                    _available.AddRange(_pool);
                int index = Random.Range(0, _available.Count);
                results.Add(_available[index]);
                _available.RemoveAt(index);
            }
        }
    }
}