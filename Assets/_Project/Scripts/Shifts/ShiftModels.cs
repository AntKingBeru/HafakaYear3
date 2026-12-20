// Shared work-day types: the phases of one work day.
namespace Hafaka.Shifts
{
    // NOTE: In order. Supplier and Summary are screens (clock stopped); Prep, CustomerHours and AfterHours run the clock.
    public enum DayPhase { None, Supplier, Prep, CustomerHours, AfterHours, Summary }
}