using Hafaka.CodeWords;
using Hafaka.Customers;
using Hafaka.Inspection;
using Hafaka.Items;
using Hafaka.Selling;
using Hafaka.Shifts;
using Hafaka.Supplier;
using Hafaka.TimeSystem;
using UnityEngine;

namespace Hafaka.DebugTools
{
    public class GameFlowDebugDriver : MonoBehaviour
    {
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private CustomerWindow window;
        [SerializeField] private CustomerServiceDesk desk;
        [SerializeField] private RegisterCheckout register;
        [SerializeField] private InspectionController inspection;
        [SerializeField] private ShiftCycleController cycle;
        [SerializeField] private ShiftRunner runner;
        [SerializeField] private GameClock clock;
        [SerializeField] private CodeWordLedger codeWords;

        [ContextMenu("1 Supplier - Order one of each item")]
        private void OrderOneOfEach()
        {
            foreach (var item in catalog.Items)
            {
                if (!item)
                    continue;
                OrderCheck check = supplier.CheckOrder(item, 1);
                if (check == OrderCheck.Ok)
                    supplier.TryOrder(item, 1);
                else
                    Debug.Log($"[Debug] Couldn't order {item.DisplayName}: {check}.");
            }
        }

        [ContextMenu("2 Supplier - Finish visit")]
        private void FinishSupplierVisit() => supplier.FinishVisit();

        [ContextMenu("3 Customer - Sell the item on the register")]
        private void SellRegisterItem()
        {
            if (!register.HasItem)
            {
                Debug.Log("[Debug] Nothing on the register.");
                return;
            }
            if (!register.TrySell())
                Debug.Log("[Debug] Not sold – that's not what the customer asked for.");
        }

        [ContextMenu("4 Customer - Send away")]
        private void SendAway() => desk.SendAway();

        [ContextMenu("5 Customer - Force a snitch check")]
        private void ShowBannedItem() => window.ReportBannedItemVisible();

        [ContextMenu("6 Inspector - Complete inspection")]
        private void CompleteInspection() => inspection.Complete();

        [ContextMenu("7 Summary - Continue to next day")]
        private void ContinueToNextDay() => cycle.AcknowledgeSummary();

        [ContextMenu("Cheat - Sell first wanted item without having it")]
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
        
        [ContextMenu("Cheat - Fast-forward to end of phase")]
        private void FastForwardPhase()
        {
            if (!clock.IsRunning)
            {
                Debug.Log($"[Debug] Only while the clock runs (prep, customer hours, after hours) – now: {cycle.Phase}.");
                return;
            }
            clock.CompleteNow();
        }
        
        [ContextMenu("Cheat - Skip to after hours")]
        private void SkipToAfterHours()
        {
            if (!runner.IsRunning)
            {
                Debug.Log($"[Debug] Only works during customer hours (now: {cycle.Phase}).");
                return;
            }

            Debug.Log("[Debug] Skipping the rest of customer hours.");
            runner.EndEarly();
        }

        [ContextMenu("Log code words")]
        private void LogCodeWords() =>
            Debug.Log($"[Debug] Current: {codeWords.CurrentWord} | Previous: {string.Join(", ", codeWords.PreviousWords)}");
    }
}