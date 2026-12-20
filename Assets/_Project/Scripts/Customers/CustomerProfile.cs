// A customer the designers wrote: name and model, hidden status, the general line they always say, and the two info
// texts hacking unlocks.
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
        [Tooltip("For the team – not shown in the game right now. Letters, numbers and - / . _ only.")]
        [SerializeField] private string model;
        [Tooltip("Never shown to the player – decides what they want, the code word they say and how their review counts.")]
        [SerializeField] private CustomerStatus status;
        [Tooltip("What they say at the window – always shown. Tags: {codeword}, {items}.")]
        [SerializeField, TextArea(2, 4)] private string generalLine;
        [Tooltip("Unlocked by passing hacking level 1. Tags: {codeword}, {items}.")]
        [SerializeField, TextArea(2, 6)] private string level1Text;
        [Tooltip("Unlocked by passing hacking level 2. Tags: {codeword}, {items}.")]
        [SerializeField, TextArea(2, 6)] private string level2Text;
        [Tooltip("Optional. Empty = a random item of the right kind (regular / banned) every visit.")]
        [SerializeField] private List<ItemDefinition> wantedItems = new();

        // NOTE: Sanitized on read, so a bad character that slipped in (created by code, edited by hand) never reaches the game.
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
        public string GeneralLine => generalLine ?? string.Empty;
        public string Level1Text => level1Text ?? string.Empty;
        public string Level2Text => level2Text ?? string.Empty;
        public IReadOnlyList<ItemDefinition> WantedItems => wantedItems;

        // NOTE: Strips disallowed characters as soon as a field is edited in the Inspector.
        private void OnValidate()
        {
            displayName = CustomerTextRules.Sanitize(displayName);
            model = CustomerTextRules.Sanitize(model);
        }
    }
}