// Customer menu: what the customer said, Sell (the register item) and Send to night shift.
// Opens when the player clicks the customer; closes when they leave.
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Interactions;
using Hafaka.Selling;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.UI.Screens
{
    public class CustomerMenuScreen : UIScreen
    {
        [SerializeField] private RegisterCheckout register;
        [SerializeField] private CustomerServiceDesk desk;
        [Tooltip("Used to tell day from night (\"Send to night shift\" vs \"Send away\").")]
        [SerializeField] private ShiftRunner runner;

        private UnityEngine.UIElements.Label _requestLabel;
        private UnityEngine.UIElements.Label _wantsLabel;
        private UnityEngine.UIElements.Label _registerLabel;
        private UnityEngine.UIElements.Label _feedbackLabel;
        private UnityEngine.UIElements.Button _sellButton;
        private UnityEngine.UIElements.Button _sendButton;
        private CustomerData _customer; // NOTE: Who this menu is about. Null while closed.

        private void Awake()
        {
            if (!register || !desk || !runner)
                Debug.LogError("[CustomerMenuScreen] Register, Desk and Runner must be assigned.", this);
        }

        protected override void BindScreen()
        {
            _requestLabel = Find<UnityEngine.UIElements.Label>("request-label");
            _wantsLabel = Find<UnityEngine.UIElements.Label>("wants-label");
            _registerLabel = Find<UnityEngine.UIElements.Label>("register-label");
            _feedbackLabel = Find<UnityEngine.UIElements.Label>("feedback-label");
            _sellButton = BindButton("sell-button", HandleSell);
            _sendButton = BindButton("send-button", HandleSend);
            BindButton("back-button", Close);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnCustomerInteractionRequested.AddListener(HandleInteractionRequested);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnCustomerInteractionRequested.RemoveListener(HandleInteractionRequested);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
        }

        protected override void OnClosed() => _customer = null;

        private void HandleInteractionRequested(CustomerData customer)
        {
            _customer = customer;
            _feedbackLabel.text = string.Empty;
            Open();
            Redraw();
        }

        // NOTE: Served (bought everything) or sent away – either way the menu has nothing left to show.
        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (customer == _customer)
                Close();
        }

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
                return; // NOTE: That was their last item – they left and the menu already closed.
            _feedbackLabel.text = $"Sold {itemName} for {value}.";
            Redraw();
        }

        // NOTE: The customer leaves (OnCustomerLeft closes the menu); Close() is a safety net.
        private void HandleSend()
        {
            desk.SendCurrentToNight();
            Close();
        }

        private void Redraw()
        {
            if (_customer == null)
                return;

            _requestLabel.text = $"\"{_customer.RequestLine}\"";
            _wantsLabel.text = $"Still wants: {CustomerDialogueBuilder.JoinItemNames(_customer.WantedItems)}";

            bool hasItem = register && register.HasItem;
            _registerLabel.text = hasItem
                ? $"On the register: {UIText.ItemName(register.ItemOnRegister)}"
                : "The register is empty - put the item on it first.";
            _sellButton.SetEnabled(hasItem);

            bool isNight = runner && runner.CurrentShift.Type == ShiftType.Night;
            _sendButton.text = isNight ? "Send away" : "Send to night shift";
        }
    }
}