// End-of-day summary: gain, loss, net and every sale. "Continue" moves on to the next day's supplier.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Shifts;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class DaySummaryScreen : UIScreen
    {
        private const string BannedClass = "banned";

        [SerializeField] private ShiftCycleController cycle;

        private Label _titleLabel;
        private Label _gainLabel;
        private Label _lossLabel;
        private Label _netLabel;
        private ScrollView _salesList;

        private void Awake()
        {
            if (!cycle)
                Debug.LogError("[DaySummaryScreen] Cycle (ShiftCycleController) is not assigned.", this);
        }

        protected override void BindScreen()
        {
            _titleLabel = Find<Label>("title-label");
            _gainLabel = Find<Label>("gain-label");
            _lossLabel = Find<Label>("loss-label");
            _netLabel = Find<Label>("net-label");
            _salesList = Find<ScrollView>("sales-list");
            BindButton("continue-button", HandleContinue);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnDaySummaryReady.AddListener(HandleSummaryReady);
            relay.OnWorkDayStarted.AddListener(HandleWorkDayStarted);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnDaySummaryReady.RemoveListener(HandleSummaryReady);
            relay.OnWorkDayStarted.RemoveListener(HandleWorkDayStarted);
        }

        private void HandleSummaryReady(DaySummary summary)
        {
            _titleLabel.text = $"Day {summary.Day} summary";
            _gainLabel.text = $"Gain: {summary.Revenue}";
            _lossLabel.text = $"Loss: {summary.Expenses}";
            _netLabel.text = $"Net: {summary.Net}";
            FillSales(summary.Sales);
            Open();
        }

        private void FillSales(IReadOnlyList<SaleRecord> sales)
        {
            _salesList.Clear();
            if (sales == null || sales.Count == 0)
            {
                _salesList.Add(new Label("No sales today."));
                return;
            }

            foreach (var sale in sales)
            {
                string itemName = sale.Item ? sale.Item.DisplayName : "Unknown item";
                var line = new Label($"{itemName} - {sale.Value}{(sale.WasBanned ? " (banned)" : string.Empty)}");
                line.EnableInClassList(BannedClass, sale.WasBanned);
                _salesList.Add(line);
            }
        }

        // NOTE: Only asks for the next day; the screen closes when it actually starts (below).
        private void HandleContinue() => cycle.AcknowledgeSummary();

        // NOTE: Same frame the supplier screen opens – the player never gets a frame of control in between.
        private void HandleWorkDayStarted(int day) => Close();
    }
}