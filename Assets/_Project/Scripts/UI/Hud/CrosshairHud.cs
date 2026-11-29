using Hafaka.Core;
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

        protected override void OnBound() => SetShown(_crosshair, !_isAnyScreenOpen);

        private void HandleScreenStateChanged(bool isAnyScreenOpen)
        {
            _isAnyScreenOpen = isAnyScreenOpen;
            SetShown(_crosshair, !isAnyScreenOpen);
        }
    }
}