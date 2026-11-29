// One catalog row on the supplier screen: name (red if banned), prices, a quantity stepper and a Buy button.
using System;
using Hafaka.Items;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class SupplierItemRow
    {
        private const int MaxQuantity = 99; // NOTE: UI limit only – money and backroom space are checked by the supplier.

        private readonly ItemDefinition _item;
        private readonly Action<ItemDefinition, int> _onBuy;
        private readonly Label _quantityLabel;
        private int _quantity = 1;

        // NOTE: Add this to the screen's list.
        public VisualElement Root { get; }

        public SupplierItemRow(ItemDefinition item, Action<ItemDefinition, int> onBuy)
        {
            _item = item;
            _onBuy = onBuy;

            Root = new VisualElement();
            Root.AddToClassList("item-row");

            var nameLabel = new Label(item.IsBanned ? $"{item.DisplayName} (banned)" : item.DisplayName);
            nameLabel.AddToClassList("item-row__name");
            nameLabel.EnableInClassList("banned", item.IsBanned);

            var priceLabel = new Label($"Cost {item.Cost} | sells for {item.SaleValue}");
            priceLabel.AddToClassList("item-row__price");

            _quantityLabel = new Label();
            _quantityLabel.AddToClassList("item-row__quantity");

            var buyButton = new Button(Buy) { text = "Buy" };
            buyButton.AddToClassList("item-row__buy");

            Root.Add(nameLabel);
            Root.Add(priceLabel);
            Root.Add(new Button(() => ChangeQuantity(-1)) { text = "-" });
            Root.Add(_quantityLabel);
            Root.Add(new Button(() => ChangeQuantity(1)) { text = "+" });
            Root.Add(buyButton);

            RefreshQuantity();
        }

        private void Buy() => _onBuy?.Invoke(_item, _quantity);

        private void ChangeQuantity(int delta)
        {
            _quantity = Mathf.Clamp(_quantity + delta, 1, MaxQuantity);
            RefreshQuantity();
        }

        private void RefreshQuantity() => _quantityLabel.text = _quantity.ToString();
    }
}