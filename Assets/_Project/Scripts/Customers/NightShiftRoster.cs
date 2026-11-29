using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Customers
{
    public class NightShiftRoster : MonoBehaviour
    {
        private readonly List<CustomerData> _queue = new();

        // NOTE: Only customers who will actually show up (snitches excluded).
        public int EligibleCount
        {
            get
            {
                return _queue.Count(customer => !customer.HasSnitched);
            }
        }

        public void Add(CustomerData customer)
        {
            if (customer != null && !_queue.Contains(customer))
                _queue.Add(customer);
        }

        public bool TryTakeNext(out CustomerData customer)
        {
            while (_queue.Count > 0)
            {
                customer = _queue[0];
                _queue.RemoveAt(0);
                if (!customer.HasSnitched)
                    return true;
                Debug.Log($"[NightShiftRoster] {customer} snitched earlier and won't come tonight.");
            }
            customer = null;
            return false;
        }

        // NOTE: Called at the start of each work day – anyone who didn't make it last night is gone.
        public void Clear() => _queue.Clear();
    }
}