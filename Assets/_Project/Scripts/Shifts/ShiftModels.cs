// Shared shift types: which shift, a (day, shift) identifier, and how the inspector visits a shift.
using System;

namespace Hafaka.Shifts
{
    public enum ShiftType { Day, Night }

    // NOTE: Decided by InspectorScheduler, carried out by ShiftRunner.
    public enum InspectorPlan
    {
        None,
        ReplaceRandomCustomer, // NOTE: Snitch-triggered: takes one customer's place (day shift: 3rd customer or later).
        AtEndOfShift, // NOTE: Scheduled day: comes after the day shift's last customer.
        OnlyVisitor // NOTE: Snitch-triggered night shift that nobody was sent to.
    }

    public readonly struct ShiftId : IEquatable<ShiftId>
    {
        public readonly int Day;
        public readonly ShiftType Type;

        public ShiftId(int day, ShiftType type)
        {
            Day = day;
            Type = type;
        }

        // NOTE: Day d -> Night d -> Day d+1.
        public ShiftId Next => Type == ShiftType.Day ? new ShiftId(Day, ShiftType.Night) : new ShiftId(Day + 1, ShiftType.Day);
        // NOTE: The inspector never comes during the very first shift (rule 17).
        public bool IsFirstShiftOfGame => Day == 1 && Type == ShiftType.Day;

        public bool Equals(ShiftId other) => Day == other.Day && Type == other.Type;
        public override bool Equals(object obj) => obj is ShiftId other && Equals(other);
        public override int GetHashCode() => Day * 2 + (int)Type;
        public override string ToString() => $"Day {Day} {Type} shift";
    }
}