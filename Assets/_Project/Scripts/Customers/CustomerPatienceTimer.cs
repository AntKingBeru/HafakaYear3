// Counts how long the customer at the window has waited (real seconds) and sends them away when their patience runs out.
// Paused while hacking, in the pause menu and after game over.
using Hafaka.Core;
using Hafaka.MiniGame;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerPatienceTimer : MonoBehaviour
    {
        [SerializeField] private CustomerWindow window;

        private bool _isPaused; // NOTE: ESC menu.
        private bool _isHacking; // NOTE: From a level's start until the hacking screen is done (results prompt included).
        private bool _isGameOver;

        private void Awake()
        {
            if (!window)
                Debug.LogError("[CustomerPatienceTimer] Window is not assigned.", this);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnPauseChanged.AddListener(HandlePauseChanged);
            relay.OnMiniGameStarted.AddListener(HandleHackStarted);
            relay.OnMiniGameClosed.AddListener(HandleHackEnded);
            relay.OnMiniGameFailed.AddListener(HandleHackEnded);
            relay.OnMiniGameCancelled.AddListener(HandleHackCancelled);
            relay.OnGameOver.AddListener(HandleGameOver);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnPauseChanged.RemoveListener(HandlePauseChanged);
            relay.OnMiniGameStarted.RemoveListener(HandleHackStarted);
            relay.OnMiniGameClosed.RemoveListener(HandleHackEnded);
            relay.OnMiniGameFailed.RemoveListener(HandleHackEnded);
            relay.OnMiniGameCancelled.RemoveListener(HandleHackCancelled);
            relay.OnGameOver.RemoveListener(HandleGameOver);
        }

        // NOTE: Real time (unscaled) – it keeps running while the conversation window is open.
        private void Update()
        {
            if (_isPaused || _isHacking || _isGameOver || !window)
                return;
            CustomerData customer = window.CurrentCustomer;
            if (customer == null)
                return;

            customer.AddWaitTime(Time.unscaledDeltaTime);
            if (customer.WaitSeconds >= GameConfig.Reviews.PatienceSeconds)
                window.Dismiss(CustomerLeaveReason.TimedOut);
        }

        private void HandlePauseChanged(bool isPaused) => _isPaused = isPaused;
        private void HandleHackStarted(CustomerData customer, RevealTier level) => _isHacking = true;
        private void HandleHackEnded(MiniGameResult result) => _isHacking = false;
        private void HandleHackCancelled() => _isHacking = false;
        private void HandleGameOver() => _isGameOver = true;
    }
}