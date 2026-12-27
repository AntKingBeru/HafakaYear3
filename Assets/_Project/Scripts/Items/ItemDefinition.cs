// Data for one item type: name, supplier cost, banned flag, first day it's sold, how its 3D object is built, and the
// prefab spawned on delivery.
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
        [Tooltip("The first day this item shows up in the PC's order menu.")]
        [SerializeField, Min(1)] private int availableFromDay = 1;
        [Tooltip("What the Data Studio builds the prefab from (shape or imported model, size, rotation, material).")]
        [SerializeField] private ItemModelSource modelSource = new();
        [Tooltip("Spawned on the backroom shelf when the item is delivered. Built by the Data Studio from the settings above.")]
        [SerializeField] private PickupItem prefab;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public int Cost => cost;
        public int AvailableFromDay => Mathf.Max(1, availableFromDay);
        // NOTE: The checkbox – how the item starts the game.
        public bool StartsBanned => isBanned;
        // NOTE: Banned RIGHT NOW, newspaper changes included. Everything in the game reads this one.
        public bool IsBanned => ItemMarket.IsBanned(this, isBanned);
        // NOTE: Edit-time data – read by the prefab builder only; the game uses Prefab.
        public ItemModelSource ModelSource => modelSource;
        public PickupItem Prefab => prefab;

        // NOTE: Follows today's ban: x1.5 regular, x3 banned by default (GameConfig.Economy).
        public int SaleValue => GameConfig.Economy.GetSaleValue(cost, IsBanned);
    }
}