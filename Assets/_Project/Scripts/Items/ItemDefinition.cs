// Data for one item type: name, supplier cost, banned flag and the prefab spawned on delivery.
using Hafaka.Core;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Items
{
    [CreateAssetMenu(menuName = "Hafaka/Item Definition", fileName = "Item_")]
    public class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int cost = 10;
        [SerializeField] private bool isBanned;
        [Tooltip("Spawned when the item is delivered.")]
        [SerializeField] private PickupItem prefab;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public int Cost => cost;
        public bool IsBanned => isBanned;
        public PickupItem Prefab => prefab;

        // NOTE: Derived from cost: x1.5 regular, x3 banned by default (GameConfig.Economy).
        public int SaleValue => GameConfig.Economy.GetSaleValue(cost, isBanned);
    }
}