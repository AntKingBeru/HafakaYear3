// The customer's eyes: while a customer is at the window, a banned item on display or on the register makes them snitch.
using Hafaka.Core;
using Hafaka.Interactions;
using Hafaka.Storage;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerSightSensor : MonoBehaviour
    {
        private static readonly System.Predicate<PlacementSpot> VisibleToCustomers = spot => spot.IsVisibleToCustomers;

        [SerializeField] private CustomerWindow window;

        private void Reset() => window = GetComponent<CustomerWindow>();

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.AddListener(HandleCustomerArrived);
            relay.OnItemPlaced.AddListener(HandleItemPlaced);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.RemoveListener(HandleCustomerArrived);
            relay.OnItemPlaced.RemoveListener(HandleItemPlaced);
        }

        // NOTE: Checked when they step up, and every time something is put where they can see it.
        private void HandleCustomerArrived(CustomerData customer) => Look();

        private void HandleItemPlaced(PickupItem item, PlacementSpot spot)
        {
            if (spot.IsVisibleToCustomers)
                Look();
        }

        // NOTE: CustomerWindow decides whether THIS customer snitches (snitch-capable customers only, once each).
        private void Look()
        {
            if (window && window.CurrentCustomer != null && SpotRegistry.AnyBannedItem(VisibleToCustomers))
                window.ReportBannedItemVisible();
        }
    }
}