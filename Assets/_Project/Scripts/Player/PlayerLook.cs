using Hafaka.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hafaka.Player
{
    public class PlayerLook : MonoBehaviour
    {
        [Tooltip("Value / Vector2 action bound to <Mouse>/delta.")]
        [SerializeField] private InputActionReference lookAction;
        [Tooltip("Camera transform (child of the player). Pitch is applied to it; yaw is applied to this object.")]
        [SerializeField] private Transform cameraTransform;

        private float _pitch; // NOTE: Owned here and never read back from the transform, so scene tilt can't leak in.
        private bool _skipNextDelta; // NOTE: Drops the first delta after re-enabling – the cursor re-lock can cause a jump.

        // NOTE: Level start view. The body keeps only its yaw, so a tilted Player object can't skew looking or walking.
        private void Awake()
        {
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

            GameConfig.PlayerLookConfig config = GameConfig.Look;
            _pitch = Mathf.Clamp(0f, config.MinPitch, config.MaxPitch);
            if (cameraTransform)
                ApplyPitch();
        }

        private void OnEnable()
        {
            if (!cameraTransform)
            {
                Debug.LogError("[PlayerLook] Camera Transform is not assigned.", this);
                enabled = false;
                return;
            }

            if (!lookAction.TryEnable(this))
            {
                enabled = false;
                return;
            }
            _skipNextDelta = true;
        }

        private void Update()
        {
            Vector2 delta = lookAction.action.ReadValue<Vector2>();
            if (_skipNextDelta)
            {
                _skipNextDelta = false;
                return;
            }

            GameConfig.PlayerLookConfig config = GameConfig.Look;
            delta *= config.Sensitivity;

            transform.Rotate(0f, delta.x, 0f, Space.Self);

            float pitchDelta = config.InvertY ? delta.y : -delta.y;
            _pitch = Mathf.Clamp(_pitch + pitchDelta, config.MinPitch, config.MaxPitch);
            ApplyPitch();
        }

        // NOTE: Replaces the camera's whole local rotation – also clears any yaw/roll left on it in the scene.
        private void ApplyPitch() => cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }
}