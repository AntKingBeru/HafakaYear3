// The window hotspot: looking at the customer and pressing the Secondary (talk) button asks for the customer menu.
using Hafaka.Core;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerInteractable : Interactable
    {
        [SerializeField] private CustomerWindow window;

        // NOTE: Talking uses its own button, so LMB on the customer does nothing.
        public override InteractionInput RequiredInput => InteractionInput.Secondary;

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