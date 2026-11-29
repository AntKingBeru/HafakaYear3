// Right-click (⋮) menu on this component to drive the game flow in Play Mode – stands in for the UI and register.
using Hafaka.CodeWords;
using Hafaka.Customers;
using Hafaka.Inspection;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Supplier;
using UnityEngine;

namespace Hafaka.DebugTools
{
    public class GameFlowDebugDriver : MonoBehaviour
    {
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private CustomerWindow window;
        [SerializeField] private CustomerServiceDesk desk;
        [SerializeField] private InspectionController inspection;
        [SerializeField] private ShiftCycleController cycle;
        [SerializeField] private CodeWordLedger codeWords;

        [ContextMenu("1 Supplier - Order one of each item")]
        private void OrderOneOfEach()
        {
            foreach (var item in catalog.Items)
                if (item && !supplier.TryOrder(item, 1))
                    Debug.Log($"[Debug] Couldn't order {item.DisplayName} (no visit, or not enough money).");
        }

        [ContextMenu("2 Supplier - Finish visit")]
        private void FinishSupplierVisit() => supplier.FinishVisit();

        [ContextMenu("3 Customer - Sell first wanted item")]
        private void SellFirstWantedItem()
        {
            CustomerData customer = window.CurrentCustomer;
            if (customer == null || customer.WantedItems.Count == 0)
            {
                Debug.Log("[Debug] No customer to sell to.");
                return;
            }
            desk.TrySell(customer.WantedItems[0]);
        }

        [ContextMenu("4 Customer - Send to night shift")]
        private void SendToNight() => desk.SendCurrentToNight();

        [ContextMenu("5 Customer - Show them a banned item")]
        private void ShowBannedItem() => window.ReportBannedItemVisible();

        [ContextMenu("6 Inspector - Complete inspection")]
        private void CompleteInspection() => inspection.Complete();

        [ContextMenu("7 Summary - Continue to next day")]
        private void ContinueToNextDay() => cycle.AcknowledgeSummary();

        [ContextMenu("Log code words")]
        private void LogCodeWords() =>
            Debug.Log($"[Debug] Current: {codeWords.CurrentWord} | Previous: {string.Join(", ", codeWords.PreviousWords)}");
    }
}