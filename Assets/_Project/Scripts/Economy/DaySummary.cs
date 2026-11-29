// Read-only results of one work day for the summary screen: gain (revenue), loss (expenses) and every sale.
using System.Collections.Generic;
using Hafaka.Items;

namespace Hafaka.Economy
{
    public readonly struct SaleRecord
    {
        public readonly ItemDefinition Item;
        public readonly int Value;

        public SaleRecord(ItemDefinition item, int value)
        {
            Item = item;
            Value = value;
        }

        public bool WasBanned => Item != null && Item.IsBanned;
    }
    
    public readonly struct DaySummary
    {
        public readonly int Day;
        public readonly int Revenue; // NOTE: "Gain"
        public readonly int Expenses; // NOTE: "Loss" – supplies, rent
        public readonly IReadOnlyList<SaleRecord> Sales;

        public DaySummary(int day, int revenue, int expenses, IReadOnlyList<SaleRecord> sales)
        {
            Day = day;
            Revenue = revenue;
            Expenses = expenses;
            Sales = sales;
        }

        public int Net => Revenue - Expenses;
        public int SalesCount => Sales?.Count ?? 0;
    }
}