// The patience bar above the customer's head: drawn on the HUD at the anchor's screen position, empties as they wait.
using Hafaka.Customers;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class PatienceBarHud : UIView
    {
        private const string DangerClass = "patience-fill--danger";
        private const float DangerLevel = 1f / 3f; // NOTE: Red in the last third.

        [SerializeField] private CustomerPatienceTimer timer;
        [Tooltip("An empty just above the customer's head (child of StandPoint).")]
        [SerializeField] private Transform anchor;
        [Tooltip("The player's camera.")]
        [SerializeField] private Camera viewCamera;

        private VisualElement _bar;
        private VisualElement _fill;

        private void Awake()
        {
            if (!timer || !anchor || !viewCamera)
                Debug.LogError("[PatienceBarHud] Timer, Anchor and View Camera must be assigned.", this);
        }

        protected override void Bind()
        {
            _bar = Find<VisualElement>("patience");
            _fill = Find<VisualElement>("patience-fill");
        }

        protected override void OnBound() => SetShown(_bar, false);

        // NOTE: After the camera moved this frame, so the bar never lags behind the customer.
        private void LateUpdate()
        {
            if (!IsBound || !timer || !anchor || !viewCamera)
                return;

            // NOTE: z <= 0 = behind the camera, where the projection would mirror the bar onto the screen.
            var isVisible = timer.IsWaiting && viewCamera.WorldToViewportPoint(anchor.position).z > 0f;
            SetShown(_bar, isVisible);
            if (!isVisible)
                return;

            var position = RuntimePanelUtils.CameraTransformWorldToPanel(_bar.panel, anchor.position, viewCamera);
            _bar.style.left = position.x;
            _bar.style.top = position.y;

            var remaining = timer.Remaining01;
            _fill.style.width = Length.Percent(100f * remaining);
            _fill.EnableInClassList(DangerClass, remaining <= DangerLevel);
        }
    }
}