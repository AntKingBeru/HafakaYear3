using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Interactions
{
    public class PlacementSpotIndicator : MonoBehaviour
    {
        [SerializeField] private PlacementSpot spot;
        [Tooltip("Visual marker child. Must NOT be this GameObject, must not contain the Anchor, and should have no collider.")]
        [SerializeField] private GameObject marker;

        // NOTE: The item currently in the player's hands, tracked from events (null = hands empty).
        private PickupItem _heldItem;

        private void Reset() => spot = GetComponent<PlacementSpot>();

        private void OnEnable()
        {
            SetMarkerVisible(false);
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
            {
                Debug.LogError("[PlacementSpotIndicator] GameEventsRelay missing.", this);
                return;
            }
            relay.OnItemPickedUp.AddListener(HandleItemPickedUp);
            relay.OnItemPlaced.AddListener(HandleItemPlaced);
            relay.OnItemRemoved.AddListener(HandleItemRemoved);
            relay.OnSpotAccessChanged.AddListener(HandleSpotAccessChanged);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnItemPickedUp.RemoveListener(HandleItemPickedUp);
            relay.OnItemPlaced.RemoveListener(HandleItemPlaced);
            relay.OnItemRemoved.RemoveListener(HandleItemRemoved);
            relay.OnSpotAccessChanged.RemoveListener(HandleSpotAccessChanged);
        }

        private void HandleItemPickedUp(PickupItem item)
        {
            _heldItem = item;
            Refresh();
        }

        // NOTE: Placing the held item empties the hands; any placement can also fill this spot up.
        private void HandleItemPlaced(PickupItem item, PlacementSpot placedOn)
        {
            if (item == _heldItem)
                _heldItem = null;
            Refresh();
        }

        // NOTE: A sale frees a register slot – the marker may need to appear.
        private void HandleItemRemoved(PickupItem item) => Refresh();

        private void HandleSpotAccessChanged(PlacementSpot changedSpot, bool isOpen)
        {
            if (changedSpot == spot)
                Refresh();
        }

        private void Refresh() => SetMarkerVisible(_heldItem && spot && spot.CanAccept(_heldItem));

        private void SetMarkerVisible(bool isVisible)
        {
            if (marker && marker != gameObject)
                marker.SetActive(isVisible);
        }
    }
}