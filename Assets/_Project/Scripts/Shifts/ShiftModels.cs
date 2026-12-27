// Shared work-day types: the phases of one work day.
namespace Hafaka.Shifts
{
    // NOTE: In order. Prep and CustomerHours run the clock. AfterHours waits for the player to end the day at the PC.
    // Prep is skipped on shifts with 0 prep seconds.
    public enum DayPhase { None, Prep, CustomerHours, AfterHours, Summary }
}