using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Economy;
using Hafaka.Interactions;
using Hafaka.Items;
using Hafaka.MiniGame;
using Hafaka.Shifts;
using Hafaka.TimeSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Hafaka.DebugTools
{
    public class GameFlowDebugLogger : MonoBehaviour
    {
        [SerializeField] private GameClock clock;

        private void OnEnable() => Bind(true);
        private void OnDisable() => Bind(false);
        
        private void Bind(bool subscribe)
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay r))
                return;
            Toggle(r.OnScreenStateChanged, LogScreenState, subscribe);
            Toggle(r.OnWorkDayStarted, LogWorkDayStarted, subscribe);
            Toggle(r.OnDayPhaseChanged, LogDayPhase, subscribe);
            Toggle(r.OnCustomerHoursStarted, LogCustomerHoursStarted, subscribe);
            Toggle(r.OnCustomerHoursEnded, LogCustomerHoursEnded, subscribe);
            Toggle(r.OnHourMark, LogHourMark, subscribe);
            Toggle(r.OnCustomerArrived, LogCustomerArrived, subscribe);
            Toggle(r.OnCustomerLeft, LogCustomerLeft, subscribe);
            Toggle(r.OnCustomerSnitched, LogSnitched, subscribe);
            Toggle(r.OnCustomerInteractionRequested, LogCustomerInteraction, subscribe);
            Toggle(r.OnMiniGameStarted, LogMiniGameStarted, subscribe);
            Toggle(r.OnMiniGameTimeUp, LogMiniGameTimeUp, subscribe);
            Toggle(r.OnMiniGameClosed, LogMiniGameClosed, subscribe);
            Toggle(r.OnMiniGameCancelled, LogMiniGameCancelled, subscribe);
            Toggle(r.OnItemPickedUp, LogItemPickedUp, subscribe);
            Toggle(r.OnItemPlaced, LogItemPlaced, subscribe);
            Toggle(r.OnItemRemoved, LogItemRemoved, subscribe);
            Toggle(r.OnSpotAccessChanged, LogSpotAccess, subscribe);
            Toggle(r.OnItemSold, LogItemSold, subscribe);
            Toggle(r.OnMoneyChanged, LogMoney, subscribe);
            Toggle(r.OnSupplierArrived, LogSupplierArrived, subscribe);
            Toggle(r.OnCodeWordIssued, LogCodeWord, subscribe);
            Toggle(r.OnSupplyPurchased, LogSupplyPurchased, subscribe);
            Toggle(r.OnSupplyDelivered, LogSupplyDelivered, subscribe);
            Toggle(r.OnInspectorArrived, LogInspectorArrived, subscribe);
            Toggle(r.OnInspectionCompleted, LogInspectionCompleted, subscribe);
            Toggle(r.OnDaySummaryReady, LogDaySummary, subscribe);
        }

        private void LogScreenState(bool anyOpen) => Log(anyOpen ? "Screen opened – time frozen." : "All screens closed.");
        private void LogWorkDayStarted(int day) => Log($"===== WORK DAY {day} =====");
        private void LogDayPhase(int day, DayPhase phase) => Log($"Phase: {phase}.");
        private void LogCustomerHoursStarted(int day) => Log("Kiosk open – customers start coming.");
        private void LogCustomerHoursEnded(int day) => Log("Customer hours over.");
        private void LogHourMark(GameTime time) => Log("Hour mark.");
        private void LogSnitched(CustomerData c) => Log($"!!! {c} SNITCHED.");
        private void LogCustomerInteraction(CustomerData c) => Log($"Player talked to {c}.");
        private void LogMiniGameStarted(CustomerData c) => Log($"Mini-game started for {(c != null ? c.ToString() : "a test run")}.");
        private void LogMiniGameTimeUp(MiniGameResult r) => Log($"Mini-game over: {r.Score} solved → {r.Tier}.");
        private void LogMiniGameClosed(MiniGameResult r) => Log("Mini-game closed.");
        private void LogMiniGameCancelled() => Log("Mini-game cancelled.");
        private void LogItemPickedUp(PickupItem item) => Log($"Picked up {ItemName(item)}.");
        private void LogItemPlaced(PickupItem item, PlacementSpot spot) => Log($"{ItemName(item)} stored in {spot.name} ({spot.Kind}).");
        private void LogItemRemoved(PickupItem item) => Log($"{ItemName(item)} removed from the kiosk.");
        private void LogSpotAccess(PlacementSpot spot, bool isOpen) => Log($"{spot.name} {(isOpen ? "opened" : "closed")}.");
        private void LogMoney(int balance) => Log($"Money: {balance}");
        private void LogSupplierArrived() => Log("Supplier arrived at the back of the kiosk.");
        private void LogCodeWord(string word) => Log($"New code word: \"{word}\"");
        private void LogInspectorArrived() => Log(">>> INSPECTOR at the window.");
        private void LogInspectionCompleted() => Log(">>> Inspection complete – customer hours end.");

        private void LogCustomerArrived(CustomerData c)
        {
            string behaviour = c.Behaviour ? c.Behaviour.DisplayName : "default";
            Log($"{c} [{behaviour}] wants {CustomerDialogueBuilder.JoinItemNames(c.WantedItems)}. " +
                $"Word: {c.SpokenCodeWord ?? "-"}. Says: \"{c.RequestLine}\"");
        }

        private void LogCustomerLeft(CustomerData c, CustomerLeaveReason reason) => Log($"{c} left ({reason}).");

        private void LogItemSold(CustomerData c, ItemDefinition item, int value) =>
            Log($"Sold {item.DisplayName} to {c} for {value}.");

        private void LogSupplyPurchased(ItemDefinition item, int quantity, int total) =>
            Log($"Ordered {quantity} x {item.DisplayName} for {total}.");

        private void LogSupplyDelivered(ItemDefinition[] items) => Log($"Delivery: {items.Length} item(s).");

        private void LogDaySummary(DaySummary s) =>
            Log($"SUMMARY day {s.Day}: gain {s.Revenue}, loss {s.Expenses}, net {s.Net}, sales {s.SalesCount}.");

        private static string ItemName(PickupItem item) =>
            !item ? "(nothing)" : item.Definition ? item.Definition.DisplayName : item.name;

        private void Log(string message)
        {
            if (!GameConfig.DebugOptions.LogFlowEvents)
                return;
            string stamp = clock ? clock.Now.ToString() : "--";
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