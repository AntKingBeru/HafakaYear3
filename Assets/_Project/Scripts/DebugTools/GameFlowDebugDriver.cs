// Right-click (⋮) menu on this component: testing shortcuts and cheats for the game flow in Play Mode.
using Hafaka.Core;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Economy;
using Hafaka.Reviews;
using Hafaka.Selling;
using Hafaka.MiniGame;
using Hafaka.Supplier;
using Hafaka.CodeWords;
using Hafaka.Customers;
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
        [SerializeField] private ShiftCycleController cycle;
        [SerializeField] private ShiftRunner runner;
        [SerializeField] private GameClock clock;
        [SerializeField] private CodeWordLedger codeWords;
        [SerializeField] private SuspicionMeter meter;
        [SerializeField] private RentLedger rent;

        [ContextMenu("1 Supplier - Order one of each item")]
        private void OrderOneOfEach()
        {
            foreach (var item in catalog.Items)
            {
                if (!item)
                    continue;
                var check = supplier.CheckOrder(item, 1);
                if (check == OrderCheck.Ok)
                    supplier.TryOrder(item, 1);
                else
                    Debug.Log($"[Debug] Couldn't order {item.DisplayName}: {check}.");
            }
        }

        [ContextMenu("2a PC - Pay rent")]
        private void PayRent() => Debug.Log(rent.TryPay() ? "[Debug] Rent paid." : "[Debug] No rent due, or not enough money.");

        // NOTE: Works in after hours only – the same as the PC's button.
        [ContextMenu("2b PC - End the day")]
        private void EndDay() => cycle.EndDay();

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

        // NOTE: As if their patience ran out – the timeout review applies.
        [ContextMenu("5 Customer - Run out of patience")]
        private void RunOutOfPatience()
        {
            if (window.CurrentCustomer == null)
            {
                Debug.Log("[Debug] No customer at the window.");
                return;
            }
            window.Dismiss(CustomerLeaveReason.TimedOut);
        }

        [ContextMenu("6 Summary - Continue to next day")]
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

        [ContextMenu("Cheat - Unlock all customer info")]
        private void UnlockAllInfo()
        {
            CustomerData customer = window.CurrentCustomer;
            if (customer == null)
            {
                Debug.Log("[Debug] No customer at the window.");
                return;
            }
            customer.Unlock(RevealTier.Level2);
            Debug.Log($"[Debug] {customer.Name}'s info unlocked – reopen the conversation window to see it.");
        }

        [ContextMenu("Cheat - Suspicion + one section")]
        private void RaiseSuspicion() => meter.Add(GameConfig.Suspicion.SectionPoints);

        [ContextMenu("Cheat - Suspicion - one section")]
        private void LowerSuspicion() => meter.Add(-GameConfig.Suspicion.SectionPoints);

        // NOTE: As if the clock ran out: prep -> open, after hours -> summary. In customer hours the customer at the window
        // still finishes.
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

        // NOTE: Ends customer hours now: the customer at the window leaves WITHOUT a review.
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