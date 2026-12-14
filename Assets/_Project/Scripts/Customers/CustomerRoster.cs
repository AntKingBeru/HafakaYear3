using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Customers
{
    [CreateAssetMenu(menuName = "Hafaka/Customer Roster", fileName = "CustomerRoster")]
    public class CustomerRoster : ScriptableObject
    {
        [SerializeField] private List<CustomerProfile> profiles = new();

        public IReadOnlyList<CustomerProfile> Profiles => profiles;
    }
}