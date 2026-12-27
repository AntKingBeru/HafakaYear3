// Counts how long the customer at the window has waited (real seconds) and sends them away when their patience runs out.
// The patience bar reads what's left from here.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerPatienceTimer : MonoBehaviour
    {
        [SerializeField] private CustomerWindow window;
        [SerializeField] private ActionTimeGate gate;

        public bool IsWaiting => window && window.CurrentCustomer != null;

        // NOTE: 1 = just arrived, 0 = about to leave. 0 when nobody is at the window.
        public float Remaining01 =>
            IsWaiting ? 1f - Mathf.Clamp01(window.CurrentCustomer.WaitSeconds / GameConfig.Reviews.PatienceSeconds) : 0f;

        private void Awake()
        {
            if (!window || !gate)
                Debug.LogError("[CustomerPatienceTimer] Window and Gate (ActionTimeGate) must be assigned.", this);
        }

        // NOTE: Keeps running while the conversation window or the PC is open.
        private void Update()
        {
            if (!IsWaiting || (gate && gate.IsFrozen))
                return;

            var customer = window.CurrentCustomer;
            customer.AddWaitTime(Time.deltaTime);
            if (customer.WaitSeconds >= GameConfig.Reviews.PatienceSeconds)
                window.Dismiss(CustomerLeaveReason.TimedOut);
        }
    }
}