using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Shifts
{
    public class InspectorArrivalPicker
    {
        private float _targetMinute;
        
        public void Reset(float startMinute, float endMinute)
        {
            float latestTarget = Mathf.Max(startMinute, endMinute - GameConfig.Shifts.MaxCustomerGapMinutes);
            _targetMinute = Random.Range(startMinute, latestTarget);
        }
        
        public bool ShouldReplaceNow(int arrivalsSoFar, float currentMinute) =>
            arrivalsSoFar >= GameConfig.Inspector.EarliestDayShiftSlot && currentMinute >= _targetMinute;
    }
}