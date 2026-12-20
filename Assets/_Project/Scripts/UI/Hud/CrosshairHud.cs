// Shows the crosshair during play and hides it while any screen is open.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class CrosshairHud : UIView
    {
        private VisualElement _crosshair;
        private bool _isAnyScreenOpen; // NOTE: Kept so a UI reload can redraw it.

        protected override void Bind() => _crosshair = Find<VisualElement>("crosshair");

        protected override void Subscribe(GameEventsRelay relay) => relay.OnScreenStateChanged.AddListener(HandleScreenStateChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnScreenStateChanged.RemoveListener(HandleScreenStateChanged);

        // NOTE: Pull from the single tracker (found by code) – its first broadcast may have happened before this bound.
        protected override void OnBound()
        {
            if (ScreenStateTracker.TryGet(out ScreenStateTracker screens))
                _isAnyScreenOpen = screens.IsAnyOpen;
            SetShown(_crosshair, !_isAnyScreenOpen);
        }

        private void HandleScreenStateChanged(bool isAnyScreenOpen)
        {
            _isAnyScreenOpen = isAnyScreenOpen;
            SetShown(_crosshair, !isAnyScreenOpen);
        }
    }
}