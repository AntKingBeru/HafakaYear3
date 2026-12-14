using System.Collections.Generic;
using Hafaka.Items;
using Hafaka.MiniGame;

namespace Hafaka.Customers
{
    public class CustomerData
    {
        private static int _nextId = 1;

        private readonly List<ItemDefinition> _requestedItems;
        private readonly List<ItemDefinition> _wantedItems;

        public CustomerData(CustomerProfile profile, IReadOnlyList<ItemDefinition> wantedItems, string spokenCodeWord)
        {
            Id = _nextId++;
            Profile = profile;
            _requestedItems = new List<ItemDefinition>(wantedItems);
            _wantedItems = new List<ItemDefinition>(wantedItems);
            SpokenCodeWord = spokenCodeWord;
        }

        public int Id { get; }
        public CustomerProfile Profile { get; }
        public string Name => Profile.DisplayName;
        public string Model => Profile.Model;
        public CustomerStatus Status => Profile.Status;
        public string SpokenCodeWord { get; }
        public bool HasSnitched { get; private set; }
        public RevealTier? RevealedTier { get; private set; }
        public bool HasPlayedMiniGame => RevealedTier.HasValue;
        
        public IReadOnlyList<ItemDefinition> RequestedItems => _requestedItems;
        public IReadOnlyList<ItemDefinition> WantedItems => _wantedItems;
        public bool IsSatisfied => _wantedItems.Count == 0;
        public bool CanSnitch => Status.CanSnitch();

        public bool Wants(ItemDefinition item) => item && _wantedItems.Contains(item);
        
        internal bool TryBuy(ItemDefinition item) => item && _wantedItems.Remove(item);
        
        internal bool TryRegisterBannedSighting()
        {
            if (!CanSnitch || HasSnitched)
                return false;
            HasSnitched = true;
            return true;
        }
        
        internal void Reveal(RevealTier tier)
        {
            RevealedTier ??= tier;
        }
        
        public override string ToString() => $"{Name} #{Id} ({Status})";
    }
}