using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Systems
{
    public class CursorLockController : MonoBehaviour
    {
        // NOTE: Desired state. Kept separately because the OS/editor can unlock the cursor behind our back (alt-tab).
        private bool _shouldLock;

        private void OnEnable()
        {
            GameEventsRelay relay = GameEventsRelay.Instance;
            if (!relay)
            {
                Debug.LogError("[CursorLockController] GameEventsRelay missing.", this);
                return;
            }
            
            relay.OnScreenStateChanged.AddListener(HandleScreenStateChanged);
        }

        private void OnDisable()
        {
            GameEventsRelay relay = GameEventsRelay.Instance;
            if (relay)
                relay.OnScreenStateChanged.RemoveListener(HandleScreenStateChanged);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
                ApplyCursorState();
        }

        private void HandleScreenStateChanged(bool isAnyScreenOpen)
        {
            _shouldLock = !isAnyScreenOpen;
            ApplyCursorState();
        }

        private void ApplyCursorState()
        {
            Cursor.lockState = _shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !_shouldLock;
        }
    }
}