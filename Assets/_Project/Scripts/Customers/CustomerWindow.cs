// The kiosk window: holds the single visitor being served (customer or inspector) and announces arrivals/departures.
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerWindow : MonoBehaviour
    {
        public CustomerData CurrentCustomer { get; private set; }
        public bool IsInspectorPresent { get; private set; }
        public bool IsOccupied => CurrentCustomer != null || IsInspectorPresent;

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

        // NOTE: Clears the window BEFORE raising the event, so listeners already see it as free.
        public void Dismiss(CustomerLeaveReason reason)
        {
            if (CurrentCustomer == null)
                return;
            CustomerData leaving = CurrentCustomer;
            CurrentCustomer = null;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerLeft.Invoke(leaving, reason);
        }

        // NOTE: Arrival/completion events are raised by InspectionController.
        public void PresentInspector() => IsInspectorPresent = true;
        public void ClearInspector() => IsInspectorPresent = false;
        
        public void ReportBannedItemVisible()
        {
            if (CurrentCustomer == null || !CurrentCustomer.TryRegisterBannedSighting())
                return;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerSnitched.Invoke(CurrentCustomer);
        }
    }
}