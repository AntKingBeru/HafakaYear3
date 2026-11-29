// Owns the paused state: ESC toggles it, and while paused it counts as an open screen (time and player stop).
using Hafaka.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hafaka.Systems
{
    public class PauseController : MonoBehaviour
    {
        [Tooltip("Button action bound to <Keyboard>/escape.")]
        [SerializeField] private InputActionReference pauseAction;

        public bool IsPaused { get; private set; }

        private void OnEnable()
        {
            if (!pauseAction.TryEnable(this))
            {
                enabled = false;
                return;
            }
            pauseAction.action.performed += OnPausePerformed;
        }

        private void OnDisable()
        {
            if (pauseAction.IsValid())
                pauseAction.action.performed -= OnPausePerformed;
        }

        private void OnPausePerformed(InputAction.CallbackContext _) => SetPaused(!IsPaused);

        // NOTE: Public so the pause menu's "Resume" button can call SetPaused(false).
        public void SetPaused(bool paused)
        {
            if (IsPaused == paused)
                return;
            IsPaused = paused;

            if (ScreenStateTracker.TryGet(out ScreenStateTracker screens))
            {
                if (paused)
                    screens.Open(this);
                else
                    screens.Close(this);
            }
            else
            {
                Debug.LogError("[PauseController] No ScreenStateTracker in the scene – pausing won't stop time or free the cursor.", this);
            }

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnPauseChanged.Invoke(paused);
        }
    }
}