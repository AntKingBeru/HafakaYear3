using Hafaka.Core;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Interactions
{
    [DisallowMultipleComponent]
    public class PickupItem : Interactable
    {
        [Tooltip("Which item this is. Deliveries set it automatically; set it by hand only for items placed in the scene.")]
        [SerializeField] private ItemDefinition definition;
        
        private Collider[] _colliders;
        private bool[] _colliderDefaults; // NOTE: Original enabled state per collider, restored on placement.
        private Rigidbody _rigidbody; // NOTE: Optional. Becomes kinematic on first pickup and stays that way.

        public ItemDefinition Definition => definition;
        // NOTE: The spot this item currently sits on (null if loose or held).
        public PlacementSpot CurrentSpot { get; private set; }

        private void Awake()
        {
            _colliders = GetComponentsInChildren<Collider>(true);
            _colliderDefaults = new bool[_colliders.Length];
            for (var i = 0; i < _colliders.Length; i++)
                _colliderDefaults[i] = _colliders[i].enabled;

            _rigidbody = GetComponent<Rigidbody>();
        }
        
        // NOTE: Called by DeliveryZone right after spawning, so the prefab and the ordered item can never disagree.
        public void Bind(ItemDefinition itemDefinition) => definition = itemDefinition;

        public override bool CanInteract(ItemHolder holder)
        {
            if (!holder)
                return false;
            // NOTE: Items behind a closed cover can't be reached, even through gaps.
            if (CurrentSpot && !CurrentSpot.IsAccessible)
                return false;
            if (!holder.IsHolding)
                return true;
            // NOTE: Holding something = swap – only with an item stored in a spot, never a loose one.
            return CurrentSpot && holder.CurrentItem != this && CurrentSpot.CanSwapIn(holder.CurrentItem);
        }

        public override void Interact(ItemHolder holder)
        {
            if (!CanInteract(holder))
                return;
            SetFocused(false);

            if (holder.IsHolding)
                SwapWithHeld(holder);
            else
                PickUp(holder);
        }
        
        // NOTE: Removes the item from the game (sold at the register). Frees its slot first.
        public void Consume()
        {
            LeaveSpot();
            SetFocused(false);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnItemRemoved.Invoke(this);
            Destroy(gameObject);
        }

        // NOTE: Called by ItemHolder. Collisions off so the item never pushes the player or blocks the interaction ray.
        internal void AttachTo(Transform holdPoint)
        {
            FreezePhysics();
            SetCollidersEnabled(false);
            SnapTo(holdPoint);
        }

        // NOTE: Called by PlacementSpot.Store. Also freezes physics – fresh deliveries were never held.
        internal void PlaceOn(PlacementSpot spot, Transform slotAnchor)
        {
            CurrentSpot = spot;
            FreezePhysics();
            SnapTo(slotAnchor);
            RestoreColliders();
        }
        
        private void PickUp(ItemHolder holder)
        {
            // NOTE: Leave the spot BEFORE holding, so OnItemPickedUp listeners already see the slot as free.
            LeaveSpot();
            holder.Hold(this);
        }
        
        // NOTE: The held item takes this item's slot, then this item goes to the hands.
        // Placed event first, picked-up event second, so place-markers end up showing for THIS item.
        private void SwapWithHeld(ItemHolder holder)
        {
            PlacementSpot spot = CurrentSpot;
            int slot = spot.SlotOf(this);
            if (slot < 0)
            {
                Debug.LogError($"[PickupItem] {name} isn't in a slot of {spot.name} – swap cancelled.", this);
                return;
            }

            LeaveSpot();
            PickupItem incoming = holder.Release();
            if (!spot.Store(incoming, slot))
            {
                // NOTE: Should never happen – put everything back the way it was.
                holder.Hold(incoming);
                spot.Store(this, slot);
                return;
            }
            holder.Hold(this);
        }

        private void LeaveSpot()
        {
            if (!CurrentSpot)
                return;
            PlacementSpot spot = CurrentSpot;
            CurrentSpot = null;
            spot.Vacate(this);
        }

        private void SnapTo(Transform parent)
        {
            transform.SetParent(parent, true); // NOTE: worldPositionStays = true keeps world scale under scaled parents.
            transform.SetPositionAndRotation(parent.position, parent.rotation);
        }

        private void FreezePhysics()
        {
            if (!_rigidbody || _rigidbody.isKinematic)
                return;
            // NOTE: Zero velocity while still dynamic – Unity 6 warns if you set it on a kinematic body.
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.interpolation = RigidbodyInterpolation.None; // NOTE: Avoids jitter while parented to the camera.
            _rigidbody.isKinematic = true;
        }

        private void SetCollidersEnabled(bool isEnabled)
        {
            foreach (var col in _colliders)
                if (col)
                    col.enabled = isEnabled;
        }

        private void RestoreColliders()
        {
            for (var i = 0; i < _colliders.Length; i++)
                if (_colliders[i])
                    _colliders[i].enabled = _colliderDefaults[i];
        }
    }
}