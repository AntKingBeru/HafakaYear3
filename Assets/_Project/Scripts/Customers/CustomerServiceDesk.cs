using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerServiceDesk : MonoBehaviour
    {
        [SerializeField] private CustomerWindow window;
        [SerializeField] private Wallet wallet;

        public bool HasCustomer => window && window.CurrentCustomer != null;

        private void Awake()
        {
            if (!window || !wallet)
                Debug.LogError("[CustomerServiceDesk] Window and Wallet must be assigned.", this);
        }
        
        public bool CanSell(ItemDefinition item) => HasCustomer && window.CurrentCustomer.Wants(item);
        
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
        
        public void SendAway()
        {
            if (HasCustomer)
                window.Dismiss(CustomerLeaveReason.Dismissed);
        }
    }
}