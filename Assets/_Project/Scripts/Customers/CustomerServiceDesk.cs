// Facade for serving the visitor at the window: sell them an item, or send them to the night shift.
using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Items;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerServiceDesk : MonoBehaviour
    {
        [SerializeField] private CustomerWindow window;
        [SerializeField] private Wallet wallet;
        [SerializeField] private NightShiftRoster nightRoster;
        [SerializeField] private ShiftRunner runner;

        public bool HasCustomer => window && window.CurrentCustomer != null;

        // NOTE: The register/UI uses this to decide whether "Sell" is available.
        public bool CanSell(ItemDefinition item) => HasCustomer && window.CurrentCustomer.Wants(item);

        // NOTE: Only the exact wanted item sells. The customer leaves once everything they wanted is bought.
        public bool TrySell(ItemDefinition item)
        {
            CustomerData customer = HasCustomer ? window.CurrentCustomer : null;
            if (customer == null || !customer.TryBuy(item))
                return false;

            int value = item.SaleValue;
            wallet.Add(value);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnItemSold.Invoke(customer, item, value);

            if (customer.IsSatisfied)
                window.Dismiss(CustomerLeaveReason.Served);
            return true;
        }

        // NOTE: Always available. At night there's no later shift, so the customer is just dismissed.
        public void SendCurrentToNight()
        {
            if (!HasCustomer)
                return;
            CustomerData customer = window.CurrentCustomer;

            if (runner.CurrentShift.Type == ShiftType.Day)
            {
                nightRoster.Add(customer);
                if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                    relay.OnCustomerSentToNight.Invoke(customer);
                window.Dismiss(CustomerLeaveReason.SentToNight);
            }
            else
            {
                window.Dismiss(CustomerLeaveReason.Dismissed);
            }
        }
    }
}