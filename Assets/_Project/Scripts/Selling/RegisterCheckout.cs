// The register: sells the item sitting on it to the customer at the window – only if it's what they asked for.
using Hafaka.Customers;
using Hafaka.Interactions;
using Hafaka.Storage;
using UnityEngine;

namespace Hafaka.Selling
{
    public class RegisterCheckout : MonoBehaviour
    {
        [Tooltip("The PlacementSpot of kind Register.")]
        [SerializeField] private PlacementSpot registerSpot;
        [SerializeField] private CustomerServiceDesk desk;

        public PickupItem ItemOnRegister => registerSpot ? registerSpot.FirstItem : null;

        // NOTE: The customer menu offers "Sell" whenever something is on the register (rule 22).
        public bool HasItem => ItemOnRegister;

        // NOTE: Lets the menu say "That's not what they asked for" before trying.
        public bool IsWantedByCustomer => HasItem && desk.CanSell(ItemOnRegister.Definition);

        private void Awake()
        {
            if (registerSpot && registerSpot.Kind != SpotKind.Register)
                Debug.LogWarning("[RegisterCheckout] Register Spot should be a PlacementSpot of kind Register.", this);
        }

        // NOTE: Sells and removes the register item. Returns false (item stays) if it isn't what the customer wanted.
        public bool TrySell()
        {
            PickupItem item = ItemOnRegister;
            if (!item || !item.Definition)
                return false;
            if (!desk.TrySell(item.Definition))
                return false;

            item.Consume();
            return true;
        }
    }
}