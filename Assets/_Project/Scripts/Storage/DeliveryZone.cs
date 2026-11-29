// The backroom shelf where supplier deliveries appear: spawns each delivered item's 3D object into a free slot.
using Hafaka.Core;
using Hafaka.Interactions;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Storage
{
    public class DeliveryZone : MonoBehaviour
    {
        [Tooltip("A PlacementSpot of kind Backroom.")]
        [SerializeField] private PlacementSpot shelf;

        // NOTE: The supplier checks this before accepting an order, so deliveries always fit.
        public int FreeSpace => shelf ? shelf.FreeSlots : 0;

        private void Awake()
        {
            if (!shelf)
                Debug.LogError("[DeliveryZone] Shelf is not assigned.", this);
            else if (shelf.Kind != SpotKind.Backroom)
                Debug.LogWarning("[DeliveryZone] Shelf should be a Backroom spot.", this);
        }

        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSupplyDelivered.AddListener(HandleSupplyDelivered);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSupplyDelivered.RemoveListener(HandleSupplyDelivered);
        }

        private void HandleSupplyDelivered(ItemDefinition[] items)
        {
            foreach (var definition in items)
                Spawn(definition);
        }

        private void Spawn(ItemDefinition definition)
        {
            if (!shelf || !definition)
                return;
            if (!definition.Prefab)
            {
                Debug.LogWarning($"[DeliveryZone] {definition.DisplayName} has no 3D object – skipped.", this);
                return;
            }

            int slot = shelf.FirstFreeSlot;
            if (slot < 0)
            {
                Debug.LogWarning($"[DeliveryZone] Backroom full – {definition.DisplayName} skipped.", this);
                return;
            }

            PickupItem item = Instantiate(definition.Prefab);
            item.name = definition.DisplayName;
            item.Bind(definition); // NOTE: The ordered item wins over whatever the prefab was set to.
            shelf.Store(item, slot);
        }
    }
}