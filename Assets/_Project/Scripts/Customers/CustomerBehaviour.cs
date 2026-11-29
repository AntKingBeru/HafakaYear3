// A customer personality: the dialogue they use (and, later, how they act). Tokens: {items}, {codeword}.
using UnityEngine;

namespace Hafaka.Customers
{
    [CreateAssetMenu(menuName = "Hafaka/Customer Behaviour", fileName = "Behaviour_")]
    public class CustomerBehaviour : ScriptableObject
    {
        [SerializeField] private string displayName;

        [Tooltip("Asking for regular items. Tokens: {items}")]
        [SerializeField, TextArea] private string[] regularRequestLines;

        [Tooltip("Asking for banned items WITH a code word. Must contain {codeword}. Tokens: {items}, {codeword}")]
        [SerializeField, TextArea] private string[] codedRequestLines;

        [Tooltip("Asking for banned items WITHOUT a code word (snitches who don't know it). Tokens: {items}")]
        [SerializeField, TextArea] private string[] uncodedRequestLines;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        
        public string GetRequestTemplate(CustomerIntent intent, bool hasCodeWord)
        {
            string[] lines = intent == CustomerIntent.RegularBuyer ? regularRequestLines
                : hasCodeWord ? codedRequestLines
                : uncodedRequestLines;
            return lines == null || lines.Length == 0 ? null : lines[Random.Range(0, lines.Length)];
        }
    }
}