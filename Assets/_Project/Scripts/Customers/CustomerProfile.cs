using System.Collections.Generic;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.Customers
{
    [CreateAssetMenu(menuName = "Hafaka/Customer Profile", fileName = "Customer_")]
    public class CustomerProfile : ScriptableObject
    {
        [Tooltip("Shown to the player. Letters, numbers and - / . _ only.")]
        [SerializeField] private string displayName;
        [Tooltip("Shown to the player. Letters, numbers and - / . _ only.")]
        [SerializeField] private string model;
        [Tooltip("Never shown to the player – decides what they want, the code word they say and whether they snitch.")]
        [SerializeField] private CustomerStatus status;
        [Tooltip("Unlocked by mini-game level 1. Tags: {codeword}, {items}.")]
        [SerializeField, TextArea(2, 6)] private string level1Text;
        [Tooltip("Unlocked by mini-game level 2. Tags: {codeword}, {items}.")]
        [SerializeField, TextArea(2, 6)] private string level2Text;
        [Tooltip("Optional. Empty = a random item of the right kind (regular / banned) every visit.")]
        [SerializeField] private List<ItemDefinition> wantedItems = new();
        
        public string DisplayName
        {
            get
            {
                string clean = CustomerTextRules.Sanitize(displayName);
                return clean.Length > 0 ? clean : name;
            }
        }

        public string Model => CustomerTextRules.Sanitize(model);
        public CustomerStatus Status => status;
        public string Level1Text => level1Text ?? string.Empty;
        public string Level2Text => level2Text ?? string.Empty;
        public IReadOnlyList<ItemDefinition> WantedItems => wantedItems;
        
        private void OnValidate()
        {
            displayName = CustomerTextRules.Sanitize(displayName);
            model = CustomerTextRules.Sanitize(model);
        }
    }
}