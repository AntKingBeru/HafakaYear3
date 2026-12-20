// Draws what the player knows about a customer in the conversation window: name, requested product, general line and
// both hacking levels ("Locked" until hacked). The hidden status is never shown.
using Hafaka.MiniGame;
using Hafaka.Customers;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class CustomerInfoPanel
    {
        private const string LockedClass = "locked";

        private readonly Label _name;
        private readonly Label _product;
        private readonly Label _line;
        private readonly Label _level1;
        private readonly Label _level2;

        // NOTE: Built by the screen on every UI reload, from that tree's labels.
        public CustomerInfoPanel(Label name, Label product, Label line, Label level1, Label level2)
        {
            _name = name;
            _product = product;
            _line = line;
            _level1 = level1;
            _level2 = level2;
        }

        public void Show(CustomerData customer)
        {
            if (customer == null)
                return;
            _name.text = customer.Name;
            _product.text = CustomerInfoText.Product(customer);
            _line.text = CustomerInfoText.GeneralLine(customer);
            ShowLevel(_level1, customer, RevealTier.Level1);
            ShowLevel(_level2, customer, RevealTier.Level2);
        }

        private static void ShowLevel(Label label, CustomerData customer, RevealTier level)
        {
            string text = CustomerInfoText.LevelText(customer, level);
            label.text = text ?? CustomerInfoText.LockedText;
            label.EnableInClassList(LockedClass, text == null);
        }
    }
}