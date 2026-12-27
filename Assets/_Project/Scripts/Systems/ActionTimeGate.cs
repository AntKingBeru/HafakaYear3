// Says whether action time is frozen: the ESC menu, a hacking level or game over. The shift clock and customer patience
// both ask here, so they always stop and continue together.
using Hafaka.Core;
using Hafaka.MiniGame;
using Hafaka.Customers;
using UnityEngine;

namespace Hafaka.Systems
{
    public class ActionTimeGate : MonoBehaviour
    {
        private bool _isPaused; // NOTE: ESC menu.
        private bool _isHacking; // NOTE: From a level's start until the hacking screen is done (results prompt included).
        private bool _isGameOver;

        public bool IsFrozen => _isPaused || _isHacking || _isGameOver;

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out var relay))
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
            if (!GameEventsRelay.TryGet(out var relay))
                return;
            relay.OnPauseChanged.RemoveListener(HandlePauseChanged);
            relay.OnMiniGameStarted.RemoveListener(HandleHackStarted);
            relay.OnMiniGameClosed.RemoveListener(HandleHackEnded);
            relay.OnMiniGameFailed.RemoveListener(HandleHackEnded);
            relay.OnMiniGameCancelled.RemoveListener(HandleHackCancelled);
            relay.OnGameOver.RemoveListener(HandleGameOver);
        }

        private void HandlePauseChanged(bool isPaused) => _isPaused = isPaused;
        private void HandleHackStarted(CustomerData customer, RevealTier level) => _isHacking = true;
        private void HandleHackEnded(MiniGameResult result) => _isHacking = false;
        private void HandleHackCancelled() => _isHacking = false;
        private void HandleGameOver() => _isGameOver = true;
    }
}