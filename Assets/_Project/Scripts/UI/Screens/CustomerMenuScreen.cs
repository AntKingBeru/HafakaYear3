// Conversation window: what the player knows about the customer, plus Sell, Try Hacking, Send away and Close.
// Opens when the player talks to the customer, stays open under the hacking screen and closes when they leave.
using Hafaka.Core;
using Hafaka.Selling;
using Hafaka.MiniGame;
using Hafaka.Customers;
using Hafaka.Interactions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class CustomerMenuScreen : UIScreen
    {
        [SerializeField] private RegisterCheckout register;
        [SerializeField] private CustomerServiceDesk desk;
        [SerializeField] private CustomerHacking hacking;

        private CustomerInfoPanel _info;
        private Label _registerLabel;
        private Label _feedbackLabel;
        private Button _sellButton;
        private Button _hackButton;
        private CustomerData _customer; // NOTE: Who this window is about. Null while closed.

        private void Awake()
        {
            if (!register || !desk || !hacking)
                Debug.LogError("[CustomerMenuScreen] Register, Desk and Hacking must be assigned.", this);
        }

        protected override void BindScreen()
        {
            _info = new CustomerInfoPanel(Find<Label>("name-label"), Find<Label>("product-label"), Find<Label>("line-label"),
                                          Find<Label>("level1-label"), Find<Label>("level2-label"));
            _registerLabel = Find<Label>("register-label");
            _feedbackLabel = Find<Label>("feedback-label");
            _sellButton = BindButton("sell-button", HandleSell);
            _hackButton = BindButton("hack-button", HandleHack);
            BindButton("send-button", HandleSendAway);
            BindButton("close-button", Close);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnCustomerInteractionRequested.AddListener(HandleInteractionRequested);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
            relay.OnMiniGameLevelPassed.AddListener(HandleHackFinished);
            relay.OnMiniGameClosed.AddListener(HandleHackFinished);
            relay.OnMiniGameCancelled.AddListener(Redraw);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnCustomerInteractionRequested.RemoveListener(HandleInteractionRequested);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
            relay.OnMiniGameLevelPassed.RemoveListener(HandleHackFinished);
            relay.OnMiniGameClosed.RemoveListener(HandleHackFinished);
            relay.OnMiniGameCancelled.RemoveListener(Redraw);
        }

        // NOTE: A reload while open redraws the same customer.
        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }

        protected override void OnClosed() => _customer = null;

        private void HandleInteractionRequested(CustomerData customer)
        {
            _customer = customer;
            _feedbackLabel.text = string.Empty;
            Open();
            Redraw();
        }

        // NOTE: Served, sent away, timed out or failed hack – the window has nothing left to show.
        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (customer == _customer)
                Close();
        }

        // NOTE: A passed level unlocks text; Back to conversation re-enables Try Hacking (if a level is left).
        private void HandleHackFinished(MiniGameResult result) => Redraw();

        // NOTE: Name and value are read BEFORE selling – a sold item is destroyed.
        private void HandleSell()
        {
            PickupItem item = register.ItemOnRegister;
            if (!item)
            {
                _feedbackLabel.text = "The register is empty.";
                Redraw();
                return;
            }

            string itemName = UIText.ItemName(item);
            int value = item.Definition ? item.Definition.SaleValue : 0;

            if (!register.TrySell())
            {
                _feedbackLabel.text = $"They don't want {itemName}.";
                Redraw();
                return;
            }

            if (!IsOpen)
                return; // NOTE: That was their last item – they left and the window already closed.
            _feedbackLabel.text = $"Sold {itemName} for {value}.";
            Redraw();
        }

        // NOTE: The hacking screen opens on top; this window stays open underneath.
        private void HandleHack()
        {
            if (_customer == null)
                return;
            _feedbackLabel.text = hacking.TryStart(_customer) ? string.Empty : "You can't hack right now.";
            Redraw();
        }

        // NOTE: The customer leaves (OnCustomerLeft closes the window); Close() is a safety net.
        private void HandleSendAway()
        {
            desk.SendAway();
            Close();
        }

        private void Redraw()
        {
            if (_customer == null)
                return;

            _info.Show(_customer);

            bool hasItem = register && register.HasItem;
            _registerLabel.text = hasItem
                ? $"On the register: {UIText.ItemName(register.ItemOnRegister)}"
                : "The register is empty - put the item on it first.";
            _sellButton.SetEnabled(hasItem);
            _hackButton.SetEnabled(hacking && hacking.CanHack(_customer));
        }
    }
}