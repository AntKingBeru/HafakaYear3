// The slots inside one PlacementSpot: where each slot sits and which item (if any) occupies it.
using System;
using System.Linq;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Storage
{
    public class ItemSlotGroup
    {
        private static readonly SlotGridLayout DefaultLayout = new();

        private readonly Transform[] _anchors;
        private readonly PickupItem[] _occupants;

        // NOTE: One slot uses the anchor itself; more slots get generated child anchors laid out by the grid.
        public ItemSlotGroup(Transform root, int capacity, SlotGridLayout layout)
        {
            capacity = Mathf.Max(1, capacity);
            _anchors = new Transform[capacity];
            _occupants = new PickupItem[capacity];

            if (capacity == 1)
            {
                _anchors[0] = root;
                return;
            }

            SlotGridLayout grid = layout ?? DefaultLayout;
            for (var i = 0; i < capacity; i++)
            {
                Transform slot = new GameObject($"Slot_{i + 1}").transform;
                slot.SetParent(root, false);
                slot.localPosition = grid.GetLocalPosition(i, capacity);
                slot.localRotation = Quaternion.identity;
                _anchors[i] = slot;
            }
        }

        public int Capacity => _occupants.Length;

        // NOTE: Unity-null aware – a destroyed item frees its slot automatically.
        public int FirstFreeIndex
        {
            get
            {
                for (var i = 0; i < _occupants.Length; i++)
                    if (!_occupants[i])
                        return i;
                return -1;
            }
        }

        public int FreeCount => _occupants.Count(occupant => !occupant);

        public Transform GetAnchor(int index) => _anchors[index];
        public PickupItem Get(int index) => _occupants[index];
        public void Set(int index, PickupItem item) => _occupants[index] = item;
        public int IndexOf(PickupItem item) => !item ? -1 : Array.IndexOf(_occupants, item);
    }
}