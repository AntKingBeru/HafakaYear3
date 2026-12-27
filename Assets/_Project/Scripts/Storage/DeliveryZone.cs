// The backroom shelf where deliveries appear: spawns each item's 3D object into a free slot. Items that don't fit wait
// and appear as soon as the player clears a slot.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Items;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Storage
{
    public class DeliveryZone : MonoBehaviour
    {
        [Tooltip("A PlacementSpot of kind Backroom.")]
        [SerializeField] private PlacementSpot shelf;

        // NOTE: Delivered but no free slot yet – paid items are never lost.
        private readonly Queue<ItemDefinition> _waiting = new();

        // NOTE: Checked before an order is accepted. Items still waiting already claim a slot.
        public int FreeSpace => shelf ? Mathf.Max(0, shelf.FreeSlots - _waiting.Count) : 0;

        private void Awake()
        {
            if (!shelf)
                Debug.LogError("[DeliveryZone] Shelf is not assigned.", this);
            else if (shelf.Kind != SpotKind.Backroom)
                Debug.LogWarning("[DeliveryZone] Shelf should be a Backroom spot.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnSupplyDelivered.AddListener(HandleSupplyDelivered);
            relay.OnItemPickedUp.AddListener(HandleItemPickedUp);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnSupplyDelivered.RemoveListener(HandleSupplyDelivered);
            relay.OnItemPickedUp.RemoveListener(HandleItemPickedUp);
        }

        private void HandleSupplyDelivered(ItemDefinition[] items)
        {
            foreach (var definition in items)
                _waiting.Enqueue(definition);
            FillShelf();
        }

        // NOTE: An item leaves its slot before this event, so a slot it freed on this shelf is already empty.
        private void HandleItemPickedUp(PickupItem item) => FillShelf();

        private void FillShelf()
        {
            if (!shelf)
                return;
            while (_waiting.Count > 0 && shelf.FirstFreeSlot >= 0) Spawn(_waiting.Dequeue());
        }

        private void Spawn(ItemDefinition definition)
        {
            if (!definition)
                return;
            if (!definition.Prefab)
            {
                Debug.LogWarning($"[DeliveryZone] {definition.DisplayName} has no 3D object – skipped.", this);
                return;
            }

            var item = Instantiate(definition.Prefab);
            item.name = definition.DisplayName;
            item.Bind(definition); // NOTE: The ordered item wins over whatever the prefab was set to.
            shelf.Store(item, shelf.FirstFreeSlot);
        }
    }
}