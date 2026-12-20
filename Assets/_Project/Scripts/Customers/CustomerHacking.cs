// Connects hacking to the customer at the window (Mediator): starts their next level, unlocks that level's info when it's
// passed, and sends them away when it's failed.
using Hafaka.Core;
using Hafaka.MiniGame;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerHacking : MonoBehaviour
    {
        [SerializeField] private MiniGameController miniGame;
        [SerializeField] private CustomerWindow window;

        private void Awake()
        {
            if (!miniGame || !window)
                Debug.LogError("[CustomerHacking] Mini Game and Window must be assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnMiniGameLevelPassed.AddListener(HandleLevelPassed);
            relay.OnMiniGameFailed.AddListener(HandleLevelFailed);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnMiniGameLevelPassed.RemoveListener(HandleLevelPassed);
            relay.OnMiniGameFailed.RemoveListener(HandleLevelFailed);
        }

        // NOTE: The conversation window enables "Try Hacking" from this. False once both levels are passed.
        public bool CanHack(CustomerData customer) =>
            customer != null && miniGame && window &&
            window.CurrentCustomer == customer && !customer.IsFullyUnlocked &&
            miniGame.State == MiniGameState.Idle && miniGame.HasPatterns;

        // NOTE: "Try Hacking" – plays the next level this customer hasn't passed.
        public bool TryStart(CustomerData customer) => CanHack(customer) && miniGame.Begin(customer, customer.NextHackLevel);

        private void HandleLevelPassed(MiniGameResult result) => result.Customer?.Unlock(result.Level);

        // NOTE: Only the customer the game was for, and only if they're still at the window. Test runs have no customer.
        private void HandleLevelFailed(MiniGameResult result)
        {
            if (result.Customer != null && window && window.CurrentCustomer == result.Customer)
                window.Dismiss(CustomerLeaveReason.HackFailed);
        }
    }
}