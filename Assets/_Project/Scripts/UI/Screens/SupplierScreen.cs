// Supplier screen: today's code word and the catalog to order from.
// Opens when the supplier arrives; "Done" ends the visit and starts the day shift.
using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Items;
using Hafaka.Supplier;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class SupplierScreen : UIScreen
    {
        [SerializeField] private SupplierService supplier;
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private Wallet wallet;

        private Label _codeWordLabel;
        private Label _moneyLabel;
        private Label _spaceLabel;
        private Label _orderLabel;
        private Label _statusLabel;
        private ScrollView _itemList;

        private void Awake()
        {
            if (!supplier || !catalog || !wallet)
                Debug.LogError("[SupplierScreen] Supplier, Catalog and Wallet must be assigned.", this);
        }

        protected override void BindScreen()
        {
            _codeWordLabel = Find<Label>("codeword-label");
            _moneyLabel = Find<Label>("money-label");
            _spaceLabel = Find<Label>("space-label");
            _orderLabel = Find<Label>("order-label");
            _statusLabel = Find<Label>("status-label");
            _itemList = Find<ScrollView>("item-list");
            BindButton("done-button", HandleDone);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnSupplierArrived.AddListener(HandleSupplierArrived);
            relay.OnSupplierVisitFinished.AddListener(Close);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnSupplierArrived.RemoveListener(HandleSupplierArrived);
            relay.OnSupplierVisitFinished.RemoveListener(Close);
        }

        private void HandleSupplierArrived()
        {
            BuildRows(); // NOTE: Rebuilt every visit, so quantities start at 1 and catalog changes show up.
            _statusLabel.text = string.Empty;
            Open();
            Redraw();
        }

        private void BuildRows()
        {
            _itemList.Clear();
            if (!catalog)
                return;

            foreach (var item in catalog.Items)
                if (item)
                    _itemList.Add(new SupplierItemRow(item, HandleBuy).Root);
        }

        // NOTE: CheckOrder first so a refusal can be explained; TryOrder repeats the same checks before paying.
        private void HandleBuy(ItemDefinition item, int quantity)
        {
            OrderCheck check = supplier.CheckOrder(item, quantity);
            _statusLabel.text = check == OrderCheck.Ok && supplier.TryOrder(item, quantity)
                ? $"Ordered {quantity} x {item.DisplayName}."
                : SupplierTexts.Describe(check);
            Redraw();
        }

        // NOTE: FinishVisit raises OnSupplierVisitFinished, which closes this screen; Close() is a safety net.
        private void HandleDone()
        {
            supplier.FinishVisit();
            Close();
        }

        private void Redraw()
        {
            _codeWordLabel.text = $"Today's code word: {supplier.CodeWord ?? "-"}";
            _moneyLabel.text = $"Money: {wallet.Balance}";

            int space = supplier.RemainingDeliverySpace;
            _spaceLabel.text = space == int.MaxValue ? "Backroom space: no limit" : $"Backroom space left: {space}";

            _orderLabel.text = SupplierTexts.OrderSummary(supplier.CurrentOrder);
        }
    }
}