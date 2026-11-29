using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Customers
{
    [CreateAssetMenu(menuName = "Hafaka/Customer Behaviour Library", fileName = "CustomerBehaviourLibrary")]
    public class CustomerBehaviourLibrary : ScriptableObject
    {
        // NOTE: Synced from Assets/_Project/Data/Customers/Behaviours by DataFolderWatcher.
        [SerializeField] private List<CustomerBehaviour> behaviours = new();

        public IReadOnlyList<CustomerBehaviour> Behaviours => behaviours;
    }
}