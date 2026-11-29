// Owns the persistent customer factory and hands out the right customer source for each shift type.
using Hafaka.CodeWords;
using Hafaka.Items;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerSourceProvider : MonoBehaviour
    {
        [SerializeField] private ItemCatalog catalog;
        [Tooltip("The auto-filled library in Assets/_Project/Data/Customers.")]
        [SerializeField] private CustomerBehaviourLibrary behaviourLibrary;
        [SerializeField] private CodeWordLedger codeWords;
        [SerializeField] private NightShiftRoster nightRoster;

        private ICustomerSource _daySource;
        private ICustomerSource _nightSource;

        private void Awake()
        {
            if (!catalog || !codeWords || !nightRoster)
                Debug.LogError("[CustomerSourceProvider] Catalog, CodeWordLedger and NightShiftRoster must be assigned.", this);
            if (!behaviourLibrary)
                Debug.LogWarning("[CustomerSourceProvider] No behaviour library – customers will use default lines.", this);
            
            var behaviours = behaviourLibrary ? behaviourLibrary.Behaviours : null;
            _daySource = new DayCustomerSource(new CustomerFactory(catalog, behaviours, codeWords));
            _nightSource = new NightCustomerSource(nightRoster);
        }

        public ICustomerSource GetSource(ShiftType type) => type == ShiftType.Day ? _daySource : _nightSource;
    }
}