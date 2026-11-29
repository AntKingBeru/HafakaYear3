using Hafaka.Core;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class MoneyHud : UIView
    {
        private Label _label;
        private int? _balance; // NOTE: Last known balance, kept so a UI reload can redraw it. Null = not announced yet.

        protected override void Bind() => _label = Find<Label>("money-label");

        // NOTE: Wallet announces the starting balance in Start.
        protected override void Subscribe(GameEventsRelay relay) => relay.OnMoneyChanged.AddListener(HandleMoneyChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnMoneyChanged.RemoveListener(HandleMoneyChanged);

        protected override void OnBound() => Redraw();

        private void HandleMoneyChanged(int balance)
        {
            _balance = balance;
            Redraw();
        }

        private void Redraw() => _label.text = _balance.HasValue ? $"Money: {_balance.Value}" : "Money: -";
    }
}