using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.Inspection
{
    public class InspectorScheduler : MonoBehaviour
    {
        private readonly HashSet<int> _snitchTriggeredDays = new();
        private int _currentDay;

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerHoursStarted.AddListener(HandleCustomerHoursStarted);
            relay.OnCustomerSnitched.AddListener(HandleCustomerSnitched);
            relay.OnInspectorArrived.AddListener(HandleInspectorArrived);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerHoursStarted.RemoveListener(HandleCustomerHoursStarted);
            relay.OnCustomerSnitched.RemoveListener(HandleCustomerSnitched);
            relay.OnInspectorArrived.RemoveListener(HandleInspectorArrived);
        }
        
        public InspectorPlan GetPlan(int day)
        {
            if (day <= 1)
                return InspectorPlan.None;
            if (IsScheduled(day))
                return InspectorPlan.AtClosing;
            return _snitchTriggeredDays.Contains(day) ? InspectorPlan.ReplaceRandomCustomer : InspectorPlan.None;
        }

        private static bool IsScheduled(int day) => GameConfig.Inspector.IsScheduledDay(day);

        private void HandleCustomerHoursStarted(int day) => _currentDay = day;
        
        private void HandleCustomerSnitched(CustomerData customer)
        {
            if (_currentDay <= 0)
                return;
            int target = _currentDay + 1;

            if (IsScheduled(target) || !_snitchTriggeredDays.Add(target))
            {
                Debug.Log($"[InspectorScheduler] Snitch by {customer} ignored – an inspector is already due on day {target}.");
                return;
            }
            Debug.Log($"[InspectorScheduler] {customer} snitched – inspector guaranteed on day {target}.");
        }

        private void HandleInspectorArrived()
        {
            if (_currentDay > 0)
                _snitchTriggeredDays.Remove(_currentDay);
        }
    }
}