// Records the current work day's sales and expenses by listening to economy events, and builds the day summary.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Economy
{
    public class WorkDayLedger : MonoBehaviour
    {
        private readonly List<SaleRecord> _sales = new();
        private int _day;
        private int _revenue;
        private int _expenses;
        
        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnWorkDayStarted.AddListener(HandleWorkDayStarted);
            relay.OnItemSold.AddListener(HandleItemSold);
            relay.OnSupplyPurchased.AddListener(HandleSupplyPurchased);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnWorkDayStarted.RemoveListener(HandleWorkDayStarted);
            relay.OnItemSold.RemoveListener(HandleItemSold);
            relay.OnSupplyPurchased.RemoveListener(HandleSupplyPurchased);
        }
        
        public void RecordExpense(int amount)
        {
            if (amount > 0)
                _expenses += amount;
        }
        
        // NOTE: Copies the sales list so the summary stays valid after the next day resets the ledger.
        public DaySummary BuildSummary() => new(_day, _revenue, _expenses, _sales.ToArray());
        
        private void HandleWorkDayStarted(int day)
        {
            _day = day;
            _sales.Clear();
            _revenue = 0;
            _expenses = 0;
        }
        
        private void HandleItemSold(CustomerData customer, ItemDefinition item, int value)
        {
            _sales.Add(new SaleRecord(item, value));
            _revenue += value;
        }

        private void HandleSupplyPurchased(ItemDefinition item, int quantity, int totalCost) => RecordExpense(totalCost);
    }
}