// The window hotspot: looking at the customer and pressing Interact asks for the customer menu (Sell / Send to night).
using Hafaka.Core;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerInteractable : Interactable
    {
        [SerializeField] private CustomerWindow window;

        protected override void Reset()
        {
            base.Reset();
            window = GetComponentInParent<CustomerWindow>();
        }

        // NOTE: Only real customers – the inspector isn't served through this menu.
        public override bool CanInteract(ItemHolder holder) => window && window.CurrentCustomer != null;

        public override void Interact(ItemHolder holder)
        {
            if (!CanInteract(holder))
                return;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerInteractionRequested.Invoke(window.CurrentCustomer);
        }
    }
}