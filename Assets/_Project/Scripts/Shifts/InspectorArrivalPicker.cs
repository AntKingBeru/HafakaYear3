using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class InspectorArrivalPicker
    {
        private ShiftType _shiftType;
        // NOTE: Day only – the first arrival at/after this minute (3rd visitor or later) is the inspector.
        private float _targetMinute;

        // NOTE: Call at the start of every shift. The target leaves room for at least one more arrival before closing.
        public void Reset(ShiftType shiftType, float startMinute, float endMinute)
        {
            _shiftType = shiftType;
            float latestTarget = Mathf.Max(startMinute, endMinute - GameConfig.Shifts.MaxCustomerGapMinutes);
            _targetMinute = Random.Range(startMinute, latestTarget);
        }

        // NOTE: Asked at every arrival while a ReplaceRandomCustomer inspector is still due.
        public bool ShouldReplaceNow(int arrivalsSoFar, int customersRemaining, float currentMinute)
        {
            if (_shiftType == ShiftType.Day)
                return arrivalsSoFar >= GameConfig.Inspector.EarliestDayShiftSlot && currentMinute >= _targetMinute;

            // NOTE: Night list is known – equal chance per remaining customer, and the last one is certain.
            return customersRemaining <= 1 || Random.Range(0, customersRemaining) == 0;
        }
    }
}