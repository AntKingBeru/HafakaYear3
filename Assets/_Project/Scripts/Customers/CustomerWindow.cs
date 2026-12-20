// The kiosk window: holds the single customer being served and announces arrivals and departures.
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerWindow : MonoBehaviour
    {
        public CustomerData CurrentCustomer { get; private set; }
        // NOTE: Only one customer at a time (rule 8).
        public bool IsOccupied => CurrentCustomer != null;

        public void Present(CustomerData customer)
        {
            if (customer == null || IsOccupied)
            {
                Debug.LogWarning("[CustomerWindow] Can't present: no customer, or the window is occupied.", this);
                return;
            }
            CurrentCustomer = customer;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerArrived.Invoke(customer);
        }

        // NOTE: THE way a customer leaves. Clears the window BEFORE raising the event, so listeners already see it as free
        // and a second Dismiss in the same frame does nothing (one review per customer).
        public void Dismiss(CustomerLeaveReason reason)
        {
            if (CurrentCustomer == null)
                return;
            CustomerData leaving = CurrentCustomer;
            CurrentCustomer = null;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerLeft.Invoke(leaving, reason);
        }
    }
}