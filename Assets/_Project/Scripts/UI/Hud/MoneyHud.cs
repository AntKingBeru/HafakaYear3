// HUD money counter (rule 27): reads the wallet whenever the UI binds, then follows every change.
using Hafaka.Core;
using Hafaka.Economy;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class MoneyHud : UIView
    {
        [Tooltip("The Wallet on GameFlow. Read when the UI binds – after a scene load that's later than the wallet's first announcement.")]
        [SerializeField] private Wallet wallet;

        private Label _label;
        private int? _balance; // NOTE: Last known balance, kept so a UI reload can redraw it. Null = unknown yet.

        private void Awake()
        {
            if (!wallet)
                Debug.LogError("[MoneyHud] Wallet is not assigned – the HUD may show '-' until the first sale or order.", this);
        }

        protected override void Bind() => _label = Find<Label>("money-label");

        protected override void Subscribe(GameEventsRelay relay) => relay.OnMoneyChanged.AddListener(HandleMoneyChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnMoneyChanged.RemoveListener(HandleMoneyChanged);

        // NOTE: Pull, then push: the current balance now, every change after via OnMoneyChanged.
        protected override void OnBound()
        {
            if (wallet)
                _balance = wallet.Balance;
            Redraw();
        }

        private void HandleMoneyChanged(int balance)
        {
            _balance = balance;
            Redraw();
        }

        private void Redraw() => _label.text = _balance.HasValue ? $"Money: {_balance.Value}" : "Money: -";
    }
}