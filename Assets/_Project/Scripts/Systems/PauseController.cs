using Hafaka.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hafaka.Systems
{
    public class PauseController : MonoBehaviour
    {
        [Tooltip("Button action bound to <Keyboard>/escape.")]
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private ScreenStateTracker screens;

        public bool IsPaused { get; private set; }
        
        private void Awake()
        {
            if (!screens)
                Debug.LogError("[PauseController] ScreenStateTracker is not assigned.", this);
        }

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

        // NOTE: Public so the UI Toolkit "Resume" button can call SetPaused(false).
        public void SetPaused(bool paused)
        {
            if (IsPaused == paused)
                return;
            IsPaused = paused;

            if (screens)
            {
                if (paused)
                    screens.Open(this);
                else
                    screens.Close(this);
            }

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnPauseChanged.Invoke(paused);
        }
    }
}