// Moves the player's camera in front of the monitor while the PC is in use, and back afterward. The player stays frozen
// until the camera is home.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine;

namespace Hafaka.Pc
{
    public class PcCameraFocus : MonoBehaviour
    {
        [Tooltip("The player's camera.")]
        [SerializeField] private Transform cameraTransform;
        [Tooltip("Where the camera goes: in front of the monitor, blue arrow pointing at the screen.")]
        [SerializeField] private Transform viewPoint;
        [Tooltip("Hidden while the PC is in use – the player's HoldPoint, so a held item doesn't cover the screen.")]
        [SerializeField] private GameObject[] hiddenWhileFocused;

        private Vector3 _homePosition; // NOTE: Local to the player, so the way back is always right.
        private Quaternion _homeRotation;
        private float _blend; // NOTE: 0 = the player's eyes, 1 = the monitor.
        private bool _isFocused;
        private bool _isAway; // NOTE: True until the camera is all the way home.

        private void Awake()
        {
            if (!cameraTransform || !viewPoint)
                Debug.LogError("[PcCameraFocus] Camera Transform and View Point must be assigned.", this);
        }

        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnPcStateChanged.AddListener(HandlePcStateChanged);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnPcStateChanged.RemoveListener(HandlePcStateChanged);
            if (_isAway)
                ReturnHome(); // NOTE: Never leave the camera or the player stuck.
        }

        private void HandlePcStateChanged(bool isInUse)
        {
            if (!cameraTransform || !viewPoint)
                return;
            _isFocused = isInUse;
            if (!isInUse || _isAway)
                return;

            _isAway = true;
            _blend = 0f;
            _homePosition = cameraTransform.localPosition;
            _homeRotation = cameraTransform.localRotation;
            SetHidden(true);
            // NOTE: Counts as an open screen of its own, so control only comes back once the camera is home.
            if (ScreenStateTracker.TryGet(out var screens))
                screens.Open(this);
        }

        private void LateUpdate()
        {
            if (!_isAway)
                return;

            _blend = Mathf.MoveTowards(_blend, _isFocused ? 1f : 0f, Time.deltaTime / GameConfig.PC.CameraMoveSeconds);
            if (!_isFocused && _blend <= 0f)
            {
                ReturnHome();
                return;
            }

            var parent = cameraTransform.parent;
            var homePosition = parent ? parent.TransformPoint(_homePosition) : _homePosition;
            var homeRotation = parent ? parent.rotation * _homeRotation : _homeRotation;
            var t = Mathf.SmoothStep(0f, 1f, _blend);
            cameraTransform.SetPositionAndRotation(Vector3.Lerp(homePosition, viewPoint.position, t),
                                                   Quaternion.Slerp(homeRotation, viewPoint.rotation, t));
        }

        private void ReturnHome()
        {
            _isAway = false;
            _isFocused = false;
            if (cameraTransform)
            {
                cameraTransform.localPosition = _homePosition;
                cameraTransform.localRotation = _homeRotation;
            }
            SetHidden(false);
            if (ScreenStateTracker.TryGet(out var screens))
                screens.Close(this);
        }

        private void SetHidden(bool isHidden)
        {
            foreach (var target in hiddenWhileFocused)
                if (target)
                    target.SetActive(!isHidden);
        }
    }
}