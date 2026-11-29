// Decides how (if at all) the inspector visits each shift: scheduled days and snitch-triggered visits.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.Inspection
{
    public class InspectorScheduler : MonoBehaviour
    {
        // NOTE: Shifts with a guaranteed inspector because someone snitched in the shift before.
        private readonly HashSet<ShiftId> _snitchTriggeredShifts = new();
        private ShiftId _currentShift;
        private bool _hasCurrentShift;

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnShiftStarted.AddListener(HandleShiftStarted);
            relay.OnCustomerSnitched.AddListener(HandleCustomerSnitched);
            relay.OnInspectorArrived.AddListener(HandleInspectorArrived);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnShiftStarted.RemoveListener(HandleShiftStarted);
            relay.OnCustomerSnitched.RemoveListener(HandleCustomerSnitched);
            relay.OnInspectorArrived.RemoveListener(HandleInspectorArrived);
        }

        // NOTE: Scheduled days win over snitch visits; a snitch-only night shift gets just the inspector.
        public InspectorPlan GetPlan(ShiftId shift, bool hasCustomers)
        {
            if (shift.IsFirstShiftOfGame)
                return InspectorPlan.None;
            if (IsScheduled(shift))
                return InspectorPlan.AtEndOfShift;
            if (!_snitchTriggeredShifts.Contains(shift))
                return InspectorPlan.None;
            if (shift.Type == ShiftType.Night && !hasCustomers)
                return InspectorPlan.OnlyVisitor;
            return InspectorPlan.ReplaceRandomCustomer;
        }

        // NOTE: Scheduled inspectors only ever come in the DAY shift.
        private static bool IsScheduled(ShiftId shift) =>
            shift.Type == ShiftType.Day && GameConfig.Inspector.IsScheduledDay(shift.Day);

        private void HandleShiftStarted(ShiftId shift)
        {
            _currentShift = shift;
            _hasCurrentShift = true;
        }

        // NOTE: Ignored if an inspector is already coming next shift.
        private void HandleCustomerSnitched(CustomerData customer)
        {
            if (!_hasCurrentShift)
                return;
            ShiftId target = _currentShift.Next;

            if (IsScheduled(target) || !_snitchTriggeredShifts.Add(target))
            {
                Debug.Log($"[InspectorScheduler] Snitch by {customer} ignored – an inspector is already due on {target}.");
                return;
            }
            Debug.Log($"[InspectorScheduler] {customer} snitched – inspector guaranteed on {target}.");
        }

        private void HandleInspectorArrived()
        {
            if (_hasCurrentShift)
                _snitchTriggeredShifts.Remove(_currentShift);
        }
    }
}