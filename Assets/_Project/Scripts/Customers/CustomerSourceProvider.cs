using Hafaka.CodeWords;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerSourceProvider : MonoBehaviour
    {
        [SerializeField] private ItemCatalog catalog;
        [Tooltip("The auto-filled roster in Assets/_Project/Data/Customers.")]
        [SerializeField] private CustomerRoster roster;
        [SerializeField] private CodeWordLedger codeWords;
        
        public ICustomerSource DaySource { get; private set; }

        private void Awake()
        {
            if (!catalog || !roster || !codeWords)
                Debug.LogError("[CustomerSourceProvider] Catalog, Roster and CodeWordLedger must be assigned.", this);

            DaySource = new DayCustomerSource(new CustomerFactory(catalog, roster ? roster.Profiles : null, codeWords));
        }
    }
}