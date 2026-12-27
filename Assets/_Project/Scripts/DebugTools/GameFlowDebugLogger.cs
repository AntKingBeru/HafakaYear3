// Logs every game-flow, storage, hacking and review event to the Console, stamped with in-game time, for testing without UI.
using Hafaka.Core;
using Hafaka.News;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Economy;
using Hafaka.Reviews;
using Hafaka.MiniGame;
using Hafaka.Customers;
using Hafaka.TimeSystem;
using Hafaka.Interactions;
using UnityEngine;
using UnityEngine.Events;

namespace Hafaka.DebugTools
{
    public class GameFlowDebugLogger : MonoBehaviour
    {
        [SerializeField] private GameClock clock;

        private void OnEnable() => Bind(true);
        private void OnDisable() => Bind(false);

        // NOTE: One list for subscribe AND unsubscribe, so they can never drift apart.
        private void Bind(bool subscribe)
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay r))
                return;
            Toggle(r.OnScreenStateChanged, LogScreenState, subscribe);
            Toggle(r.OnGameOver, LogGameOver, subscribe);
            Toggle(r.OnWorkDayStarted, LogWorkDayStarted, subscribe);
            Toggle(r.OnDayPhaseChanged, LogDayPhase, subscribe);
            Toggle(r.OnCustomerHoursStarted, LogCustomerHoursStarted, subscribe);
            Toggle(r.OnCustomerHoursEnded, LogCustomerHoursEnded, subscribe);
            Toggle(r.OnCustomerArrived, LogCustomerArrived, subscribe);
            Toggle(r.OnCustomerLeft, LogCustomerLeft, subscribe);
            Toggle(r.OnCustomerInteractionRequested, LogCustomerInteraction, subscribe);
            Toggle(r.OnMiniGameStarted, LogHackStarted, subscribe);
            Toggle(r.OnMiniGameLevelPassed, LogHackPassed, subscribe);
            Toggle(r.OnMiniGameFailed, LogHackFailed, subscribe);
            Toggle(r.OnMiniGameClosed, LogHackClosed, subscribe);
            Toggle(r.OnMiniGameCancelled, LogHackCancelled, subscribe);
            Toggle(r.OnReviewReceived, LogReview, subscribe);
            Toggle(r.OnSuspicionChanged, LogSuspicion, subscribe);
            Toggle(r.OnItemPickedUp, LogItemPickedUp, subscribe);
            Toggle(r.OnItemPlaced, LogItemPlaced, subscribe);
            Toggle(r.OnItemRemoved, LogItemRemoved, subscribe);
            Toggle(r.OnSpotAccessChanged, LogSpotAccess, subscribe);
            Toggle(r.OnItemSold, LogItemSold, subscribe);
            Toggle(r.OnMoneyChanged, LogMoney, subscribe);
            Toggle(r.OnCodeWordIssued, LogCodeWord, subscribe);
            Toggle(r.OnSupplyPurchased, LogSupplyPurchased, subscribe);
            Toggle(r.OnSupplyDelivered, LogSupplyDelivered, subscribe);
            Toggle(r.OnDaySummaryReady, LogDaySummary, subscribe);
            Toggle(r.OnRentChanged, LogRent, subscribe);
            Toggle(r.OnNewspaperPublished, LogNewspaper, subscribe);
            Toggle(r.OnShiftsCompleted, LogShiftsCompleted, subscribe);
        }

        private void LogScreenState(bool anyOpen) => Log(anyOpen ? "Screen opened – time frozen." : "All screens closed.");
        private void LogGameOver() => Log(">>> Suspicion full – the INSPECTOR arrives. GAME OVER.");
        private void LogWorkDayStarted(int day) => Log($"===== WORK DAY {day} =====");
        private void LogDayPhase(int day, DayPhase phase) => Log($"Phase: {phase}.");
        private void LogCustomerHoursStarted(int day) => Log("Kiosk open – customers start coming.");
        private void LogCustomerHoursEnded(int day) => Log("Customer hours over.");
        private void LogCustomerInteraction(CustomerData c) => Log($"Player talked to {c}.");
        private void LogCustomerLeft(CustomerData c, CustomerLeaveReason reason) => Log($"{c} left ({reason}) after {c.WaitSeconds:0.0}s.");

        // NOTE: ToString includes the hidden status – fine here, the Console is for the team only.
        private void LogCustomerArrived(CustomerData c) =>
            Log($"{c} – model {(string.IsNullOrEmpty(c.Model) ? "-" : c.Model)}, wants {ItemNames.Join(c.WantedItems)}. " +
                $"Word: {c.SpokenCodeWord ?? "-"}.");

        private void LogHackStarted(CustomerData c, RevealTier level) => Log($"Hacking level {(int)level} started on {Who(c)}.");
        private void LogHackPassed(MiniGameResult r) => Log($"Hacking level {(int)r.Level} PASSED ({r.Score}/{r.Required}) – {Who(r.Customer)}.");
        private void LogHackFailed(MiniGameResult r) => Log($"Hacking level {(int)r.Level} FAILED ({r.Score}/{r.Required}) – {Who(r.Customer)} leaves.");
        private void LogHackClosed(MiniGameResult r) => Log("Back to the conversation.");
        private void LogHackCancelled() => Log("Hacking cancelled.");

        private void LogReview(CustomerData c, ReviewBreakdown review) => Log($"Review from {c}: {review}.");
        private void LogSuspicion(int value) => Log($"Suspicion: {value}/{GameConfig.Suspicion.MaxPoints}");

        private void LogItemPickedUp(PickupItem item) => Log($"Picked up {ItemName(item)}.");
        private void LogItemPlaced(PickupItem item, PlacementSpot spot) => Log($"{ItemName(item)} stored in {spot.name} ({spot.Kind}).");
        private void LogItemRemoved(PickupItem item) => Log($"{ItemName(item)} removed from the kiosk.");
        private void LogSpotAccess(PlacementSpot spot, bool isOpen) => Log($"{spot.name} {(isOpen ? "opened" : "closed")}.");
        private void LogMoney(int balance) => Log($"Money: {balance}");
        private void LogCodeWord(string word) => Log($"New code word: \"{word}\"");

        private void LogItemSold(CustomerData c, ItemDefinition item, int value) =>
            Log($"Sold {item.DisplayName} to {c} for {value}.");

        private void LogSupplyPurchased(ItemDefinition item, int quantity, int total) =>
            Log($"Ordered {quantity} x {item.DisplayName} for {total}.");

        private void LogSupplyDelivered(ItemDefinition[] items) => Log($"Delivery: {items.Length} item(s).");

        private void LogDaySummary(DaySummary s) =>
            Log($"SUMMARY day {s.Day}: gain {s.Revenue}, loss {s.Expenses}, net {s.Net}, sales {s.SalesCount}.");
        
        // With the other log methods:
        private void LogRent(int owed) => Log(owed > 0 ? $"Rent due: {owed}." : "Rent paid.");
        private void LogShiftsCompleted(int day) => Log($"All {day} shifts completed.");
        private void LogNewspaper(NewspaperIssue n) =>
            Log($"Newspaper: banned {(n.BannedItem ? n.BannedItem.DisplayName : "-")}, " +
                $"unbanned {(n.UnbannedItem ? n.UnbannedItem.DisplayName : "-")}.");

        private static string Who(CustomerData c) => c != null ? c.ToString() : "a test run";

        private static string ItemName(PickupItem item) =>
            !item ? "(nothing)" : item.Definition ? item.Definition.DisplayName : item.name;

        private void Log(string message)
        {
            if (!GameConfig.DebugOptions.LogFlowEvents)
                return;
            var stamp = clock ? $"Day {clock.Day} {clock.CurrentSecond:0}s" : "--";
            Debug.Log($"[Flow | {stamp}] {message}", this);
        }

        private static void Toggle(UnityEvent evt, UnityAction action, bool on)
        {
            if (on)
                evt.AddListener(action);
            else
                evt.RemoveListener(action);
        }

        private static void Toggle<T>(UnityEvent<T> evt, UnityAction<T> action, bool on)
        {
            if (on)
                evt.AddListener(action);
            else
                evt.RemoveListener(action);
        }

        private static void Toggle<T0, T1>(UnityEvent<T0, T1> evt, UnityAction<T0, T1> action, bool on)
        {
            if (on)
                evt.AddListener(action);
            else
                evt.RemoveListener(action);
        }

        private static void Toggle<T0, T1, T2>(UnityEvent<T0, T1, T2> evt, UnityAction<T0, T1, T2> action, bool on)
        {
            if (on)
                evt.AddListener(action);
            else
                evt.RemoveListener(action);
        }
    }
}