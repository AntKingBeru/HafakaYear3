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
        [Tooltip("What the Data Studio builds the prefab from (shape or imported model, size, rotation, material).")]
        [SerializeField] private ItemModelSource modelSource = new();
        [Tooltip("Spawned on the backroom shelf when the item is delivered. Built by the Data Studio from the settings above.")]
        [SerializeField] private PickupItem prefab;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public int Cost => cost;
        public bool IsBanned => isBanned;
        public ItemModelSource ModelSource => modelSource;
        public PickupItem Prefab => prefab;
        
        public int SaleValue => GameConfig.Economy.GetSaleValue(cost, isBanned);
    }
}