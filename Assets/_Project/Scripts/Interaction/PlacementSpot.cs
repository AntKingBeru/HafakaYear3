using System.Collections.Generic;
using System.Linq;
using Hafaka.Core;
using Hafaka.Storage;
using UnityEngine;

namespace Hafaka.Interactions
{
    [DisallowMultipleComponent]
    public class PlacementSpot : Interactable
    {
        [Tooltip("What kind of spot this is – decides capacity and who can see into it.")]
        [SerializeField] private SpotKind kind = SpotKind.Display;
        [Tooltip("Where items sit; multi-item spots lay their slots out around it. Must NOT be under the marker. Defaults to this transform.")]
        [SerializeField] private Transform anchor;
        [Tooltip("Slot arrangement – only used when the spot holds more than one item (capacity per kind: GameConfig → Storage).")]
        [SerializeField] private SlotGridLayout slotLayout = new();
        [Tooltip("Optional door / sliding panel / trapdoor. While it's closed nothing can be placed or taken.")]
        [SerializeField] private StorageCover cover;
        [Tooltip("Trigger collider the interaction ray hits. Defaults to the collider on this object.")]
        [SerializeField] private Collider targetCollider;

        private ItemSlotGroup _slots;

        public SpotKind Kind => kind;
        public Transform Anchor => anchor ? anchor : transform;
        public bool IsAccessible => cover == null || cover.IsOpen;
        public bool IsVisibleToCustomers => SpotRules.IsVisibleToCustomers(kind);
        public bool IsVisibleToInspector => SpotRules.IsVisibleToInspector(kind);
        public int Capacity => _slots.Capacity;
        public int FreeSlots => _slots.FreeCount;
        public int FirstFreeSlot => _slots.FirstFreeIndex;

        // NOTE: Every item currently stored here (empty slots skipped).
        public IEnumerable<PickupItem> Items
        {
            get
            {
                for (var i = 0; i < _slots.Capacity; i++)
                {
                    PickupItem item = _slots.Get(i);
                    if (item)
                        yield return item;
                }
            }
        }

        public PickupItem FirstItem => Items.FirstOrDefault();

        public bool ContainsBannedItem => Items.Any(item => item.Definition && item.Definition.IsBanned);

        private void Awake()
        {
            _slots = new ItemSlotGroup(Anchor, GameConfig.Storage.GetCapacity(kind), slotLayout);

            if (!targetCollider)
                targetCollider = GetComponent<Collider>();
            if (!targetCollider)
                Debug.LogError("[PlacementSpot] Needs a collider for the interaction ray to hit.", this);
            else if (!targetCollider.isTrigger)
            {
                // NOTE: A solid spot collider would block the player and the ray to the items inside it.
                targetCollider.isTrigger = true;
                Debug.LogWarning($"[PlacementSpot] {name}: collider switched to Is Trigger.", this);
            }
        }

        private void OnEnable() => SpotRegistry.Register(this);
        private void OnDisable() => SpotRegistry.Unregister(this);

        public virtual bool CanAccept(PickupItem item) => item && IsAccessible && _slots.FirstFreeIndex >= 0;

        // NOTE: For swapping – the item being taken frees its slot, so a full spot is fine.
        public bool CanSwapIn(PickupItem item) => item && IsAccessible;

        public override bool CanInteract(ItemHolder holder) =>
            holder && holder.IsHolding && CanAccept(holder.CurrentItem);

        public override void Interact(ItemHolder holder)
        {
            if (!CanInteract(holder))
                return;
            SetFocused(false);

            int slot = _slots.FirstFreeIndex;
            PickupItem item = holder.Release();
            if (!Store(item, slot))
                holder.Hold(item); // NOTE: Should never happen – give the item back rather than lose it.
        }

        // NOTE: Looking "into" a spot at an item stored inside it targets the item (to pick it up or swap).
        public override bool DefersTo(Interactable other) => other is PickupItem item && item.CurrentSpot == this;

        // NOTE: The ONE way items enter a spot – placing, swapping and deliveries. Raises OnItemPlaced.
        public bool Store(PickupItem item, int slotIndex)
        {
            if (!item || slotIndex < 0 || slotIndex >= _slots.Capacity || _slots.Get(slotIndex))
            {
                Debug.LogWarning($"[PlacementSpot] {name}: can't store {(item ? item.name : "nothing")} in slot {slotIndex}.", this);
                return false;
            }

            _slots.Set(slotIndex, item);
            item.PlaceOn(this, _slots.GetAnchor(slotIndex));
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnItemPlaced.Invoke(item, this);
            return true;
        }

        public int SlotOf(PickupItem item) => _slots.IndexOf(item);

        // NOTE: Called by PickupItem when it leaves this spot (picked up, swapped or sold).
        internal void Vacate(PickupItem item)
        {
            int index = _slots.IndexOf(item);
            if (index >= 0)
                _slots.Set(index, null);
        }
    }
}