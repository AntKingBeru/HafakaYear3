using Hafaka.Core;
using Hafaka.MiniGame;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerTalkRouter : MonoBehaviour
    {
        [SerializeField] private MiniGameController miniGame;
        [SerializeField] private CustomerWindow window;

        private void Awake()
        {
            if (!miniGame || !window)
                Debug.LogError("[CustomerTalkRouter] Mini Game and Window must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerInteractionRequested.AddListener(HandleInteractionRequested);
            relay.OnMiniGameClosed.AddListener(HandleMiniGameClosed);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerInteractionRequested.RemoveListener(HandleInteractionRequested);
            relay.OnMiniGameClosed.RemoveListener(HandleMiniGameClosed);
        }

        private void HandleInteractionRequested(CustomerData customer)
        {
            if (customer == null)
                return;
            if (customer.HasPlayedMiniGame)
            {
                RequestMenu(customer);
                return;
            }
            
            if (!miniGame)
            {
                customer.Reveal(RevealTier.None);
                RequestMenu(customer);
                return;
            }

            if (miniGame.State == MiniGameState.Idle)
                miniGame.Begin(customer);
        }
        
        private void HandleMiniGameClosed(MiniGameResult result)
        {
            CustomerData customer = result.Customer;
            if (customer == null)
                return;

            customer.Reveal(result.Tier);
            if (window && window.CurrentCustomer == customer)
                RequestMenu(customer);
        }

        private static void RequestMenu(CustomerData customer)
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCustomerMenuRequested.Invoke(customer);
        }
    }
}