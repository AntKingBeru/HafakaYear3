// A full-screen menu: shows/hides its "screen" element and, while open, registers with ScreenStateTracker
// so time, the cursor and the player stop.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Hafaka.UI
{
    public abstract class UIScreen : UIView
    {
        // NOTE: Every screen UXML has a full-screen overlay with this name – it's what gets shown and hidden.
        private const string ScreenElementName = "screen";

        [Tooltip("Only for screens opened by clicking in the world (the customer menu): assign the action that opens it, " +
                 "if it can press UI buttons (LMB, touch, gamepad South) – so that click can't also press one of its buttons.")]
        [SerializeField] private InputActionReference openingClickAction;

        private VisualElement _screen;
        private bool _isWaitingForClickRelease;

        public bool IsOpen { get; private set; }

        // NOTE: false = something else already registers this screen (PauseController does it for the pause menu).
        protected virtual bool StopsGameplay => true;

        // NOTE: Closing first so a disabled screen can never leave time frozen.
        protected override void OnDisable()
        {
            Close();
            base.OnDisable();
        }

        protected sealed override void Bind()
        {
            _screen = Find<VisualElement>(ScreenElementName);
            BindScreen();
        }

        protected abstract void BindScreen();

        // NOTE: Re-applies open/closed (and the click guard) to a freshly loaded tree. Overrides must call base.
        protected override void OnBound()
        {
            SetShown(_screen, IsOpen);
            _screen.SetEnabled(!_isWaitingForClickRelease);
        }

        // NOTE: Hook for clearing per-visit state when the screen closes (any way it closes).
        protected virtual void OnClosed() { }

        protected virtual void Update()
        {
            if (!_isWaitingForClickRelease || openingClickAction.action.IsPressed())
                return;
            _isWaitingForClickRelease = false;
            _screen?.SetEnabled(true);
        }

        protected void Open()
        {
            if (IsOpen || !IsBound)
                return;
            IsOpen = true;
            SetShown(_screen, true);

            // NOTE: The opening press already happened; ignore buttons until it's released so its release can't click one.
            if (openingClickAction.IsValid() && openingClickAction.action.IsPressed())
            {
                _isWaitingForClickRelease = true;
                _screen.SetEnabled(false);
            }

            ReportToTracker(true);
        }

        protected void Close()
        {
            if (!IsOpen)
                return;
            IsOpen = false;
            _isWaitingForClickRelease = false;

            if (_screen != null)
            {
                _screen.SetEnabled(true);
                SetShown(_screen, false);
            }

            ReportToTracker(false);
            OnClosed();
        }

        // NOTE: Always the scene's single tracker – the same one PauseController uses, so they can never disagree.
        private void ReportToTracker(bool isOpen)
        {
            if (!StopsGameplay)
                return;

            if (!ScreenStateTracker.TryGet(out ScreenStateTracker screens))
            {
                // NOTE: Closing during scene unload may find the tracker already gone – that's fine.
                if (isOpen)
                    Debug.LogError($"[{GetType().Name}] No ScreenStateTracker in the scene – time and the player won't stop.", this);
                return;
            }

            if (isOpen)
                screens.Open(this);
            else
                screens.Close(this);
        }
    }
}