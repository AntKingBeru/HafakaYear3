// Runtime state of one customer: who they are, what they still want, the code word they say, and whether they snitched.
using System.Collections.Generic;
using Hafaka.Items;

namespace Hafaka.Customers
{
    public class CustomerData
    {
        private static int _nextId = 1; // NOTE: For logs only.

        private readonly List<ItemDefinition> _wantedItems;

        public CustomerData(CustomerBehaviour behaviour, CustomerIntent intent,
                            IReadOnlyList<ItemDefinition> wantedItems, string spokenCodeWord, string requestLine)
        {
            Id = _nextId++;
            Behaviour = behaviour;
            Intent = intent;
            _wantedItems = new List<ItemDefinition>(wantedItems);
            SpokenCodeWord = spokenCodeWord;
            RequestLine = requestLine;
        }

        public int Id { get; }
        public CustomerBehaviour Behaviour { get; }
        public CustomerIntent Intent { get; }
        // NOTE: Null when they say no code word. Can be an OLD word for snitches.
        public string SpokenCodeWord { get; }
        public string RequestLine { get; }
        public bool HasSnitched { get; private set; }

        // NOTE: Shrinks as items are bought; the customer is done when it's empty.
        public IReadOnlyList<ItemDefinition> WantedItems => _wantedItems;
        public bool IsSatisfied => _wantedItems.Count == 0;
        public bool CanSnitch => Intent != CustomerIntent.BannedBuyer;

        public bool Wants(ItemDefinition item) => item && _wantedItems.Contains(item);

        // NOTE: Removes one matching wanted item. False = not something they want.
        internal bool TryBuy(ItemDefinition item) => item && _wantedItems.Remove(item);

        // NOTE: True only the FIRST time a snitch-capable customer sees a banned item.
        internal bool TryRegisterBannedSighting()
        {
            if (!CanSnitch || HasSnitched)
                return false;
            HasSnitched = true;
            return true;
        }

        public override string ToString() => $"Customer #{Id} ({Intent})";
    }
}