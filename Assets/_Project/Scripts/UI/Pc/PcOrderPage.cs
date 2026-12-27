// The PC's order page: money, backroom space, today's catalog and what's already ordered for tomorrow.
using Hafaka.Items;
using Hafaka.Economy;
using Hafaka.Supplier;
using Hafaka.UI.Screens;
using UnityEngine.UIElements;

namespace Hafaka.UI.Pc
{
    public class PcOrderPage
    {
        private readonly SupplierService _supplier;
        private readonly ItemCatalog _catalog;
        private readonly Wallet _wallet;
        private readonly ScrollView _list;
        private readonly Label _money;
        private readonly Label _space;
        private readonly Label _order;
        private readonly Label _status;

        // NOTE: Built by PcScreen on every UI reload, from that tree's elements.
        public PcOrderPage(SupplierService supplier, ItemCatalog catalog, Wallet wallet,
                           ScrollView list, Label money, Label space, Label order, Label status)
        {
            _supplier = supplier;
            _catalog = catalog;
            _wallet = wallet;
            _list = list;
            _money = money;
            _space = space;
            _order = order;
            _status = status;
        }

        // NOTE: Rebuilt every time the page opens, so quantities start at 1 and new items show up on their day.
        public void Show()
        {
            _list.Clear();
            foreach (var item in _catalog.Items)
                if (_supplier.IsSoldToday(item))
                    _list.Add(new SupplierItemRow(item, HandleBuy).Root);
            _status.text = string.Empty;
            Redraw();
        }

        // NOTE: CheckOrder first so a refusal can be explained; TryOrder repeats the same checks before paying.
        private void HandleBuy(ItemDefinition item, int quantity)
        {
            var check = _supplier.CheckOrder(item, quantity);
            _status.text = check == OrderCheck.Ok && _supplier.TryOrder(item, quantity)
                ? $"Ordered {quantity} x {item.DisplayName}. Arrives tomorrow morning."
                : SupplierTexts.Describe(check);
            Redraw();
        }

        private void Redraw()
        {
            _money.text = $"Money: {_wallet.Balance}";
            var space = _supplier.RemainingDeliverySpace;
            _space.text = space == int.MaxValue ? "Backroom space: no limit" : $"Backroom space left: {space}";
            _order.text = SupplierTexts.OrderSummary(_supplier.CurrentOrder);
        }
    }
}