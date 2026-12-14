using Hafaka.CodeWords;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerSourceProvider : MonoBehaviour
    {
        [SerializeField] private ItemCatalog catalog;
        [Tooltip("The auto-filled library in Assets/_Project/Data/Customers.")]
        [SerializeField] private CustomerBehaviourLibrary behaviourLibrary;
        [SerializeField] private CodeWordLedger codeWords;
        
        public ICustomerSource DaySource { get; private set; }

        private void Awake()
        {
            if (!catalog || !codeWords)
                Debug.LogError("[CustomerSourceProvider] Catalog and CodeWordLedger must be assigned.", this);
            if (!behaviourLibrary)
                Debug.LogWarning("[CustomerSourceProvider] No behaviour library – customers will use default lines.", this);

            var behaviours = behaviourLibrary ? behaviourLibrary.Behaviours : null;
            DaySource = new DayCustomerSource(new CustomerFactory(catalog, behaviours, codeWords));
        }
    }
}