using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Interactions;
using Hafaka.MiniGame;
using Hafaka.Selling;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class CustomerMenuScreen : UIScreen
    {
        private const string LockedClass = "locked";

        [SerializeField] private RegisterCheckout register;
        [SerializeField] private CustomerServiceDesk desk;

        private Label _nameLabel;
        private Label _modelLabel;
        private Label _wantsLabel;
        private Label _level1Label;
        private Label _level2Label;
        private Label _registerLabel;
        private Label _feedbackLabel;
        private Button _sellButton;
        private CustomerData _customer;

        private void Awake()
        {
            if (!register || !desk)
                Debug.LogError("[CustomerMenuScreen] Register and Desk must be assigned.", this);
        }

        protected override void BindScreen()
        {
            _nameLabel = Find<Label>("name-label");
            _modelLabel = Find<Label>("model-label");
            _wantsLabel = Find<Label>("wants-label");
            _level1Label = Find<Label>("level1-label");
            _level2Label = Find<Label>("level2-label");
            _registerLabel = Find<Label>("register-label");
            _feedbackLabel = Find<Label>("feedback-label");
            _sellButton = BindButton("sell-button", HandleSell);
            BindButton("send-button", HandleSendAway);
            BindButton("back-button", Close);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnCustomerMenuRequested.AddListener(HandleMenuRequested);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnCustomerMenuRequested.RemoveListener(HandleMenuRequested);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
        }
        
        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }

        protected override void OnClosed() => _customer = null;

        private void HandleMenuRequested(CustomerData customer)
        {
            _customer = customer;
            _feedbackLabel.text = string.Empty;
            Open();
            Redraw();
        }
        
        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (customer == _customer)
                Close();
        }
        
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
                return;
            _feedbackLabel.text = $"Sold {itemName} for {value}.";
            Redraw();
        }
        
        private void HandleSendAway()
        {
            desk.SendAway();
            Close();
        }
        
        private void Redraw()
        {
            if (_customer == null)
                return;

            _nameLabel.text = _customer.Name;
            _modelLabel.text = CustomerInfoText.Model(_customer);
            _wantsLabel.text = CustomerInfoText.StillWants(_customer);
            ShowLevel(_level1Label, RevealTier.Level1);
            ShowLevel(_level2Label, RevealTier.Level2);

            bool hasItem = register && register.HasItem;
            _registerLabel.text = hasItem
                ? $"On the register: {UIText.ItemName(register.ItemOnRegister)}"
                : "The register is empty - put the item on it first.";
            _sellButton.SetEnabled(hasItem);
        }

        private void ShowLevel(Label label, RevealTier level)
        {
            string text = CustomerInfoText.LevelText(_customer, level);
            label.text = text ?? CustomerInfoText.LockedText;
            label.EnableInClassList(LockedClass, text == null);
        }
    }
}