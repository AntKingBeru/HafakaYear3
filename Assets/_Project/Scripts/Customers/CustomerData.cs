// One visit of a customer: who they are (profile), what they still want, the code word they say, how long they've
// waited, and how much of their info hacking has unlocked.
using System.Collections.Generic;
using Hafaka.Items;
using Hafaka.MiniGame;

namespace Hafaka.Customers
{
    public class CustomerData
    {
        private static int _nextId = 1; // NOTE: For logs only.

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
        // NOTE: Hidden from the player – drives the code word and how the review counts.
        public CustomerStatus Status => Profile.Status;
        public bool IsSnitch => Status == CustomerStatus.Snitch;
        // NOTE: Null when they say no code word. Can be an OLD word for snitches.
        public string SpokenCodeWord { get; }

        // NOTE: Real seconds at the window, paused while hacking (CustomerPatienceTimer). Read by the review.
        public float WaitSeconds { get; private set; }

        // NOTE: Highest hacking level passed this visit. None = nothing unlocked yet.
        public RevealTier UnlockedLevel { get; private set; } = RevealTier.None;
        public bool IsFullyUnlocked => UnlockedLevel >= RevealTier.Level2;
        // NOTE: The level "Try Hacking" plays next.
        public RevealTier NextHackLevel => IsFullyUnlocked ? RevealTier.Level2 : UnlockedLevel + 1;

        // NOTE: What they asked for on arrival (fills {items}) vs what's still missing (shrinks with each sale).
        public IReadOnlyList<ItemDefinition> RequestedItems => _requestedItems;
        public IReadOnlyList<ItemDefinition> WantedItems => _wantedItems;
        public bool IsSatisfied => _wantedItems.Count == 0;

        public bool Wants(ItemDefinition item) => item && _wantedItems.Contains(item);

        // NOTE: Removes one matching wanted item. False = not something they want (no sale, rule 21).
        internal bool TryBuy(ItemDefinition item) => item && _wantedItems.Remove(item);

        // NOTE: Called by CustomerHacking when a level is passed. Never goes back down.
        internal void Unlock(RevealTier level)
        {
            if (level > UnlockedLevel)
                UnlockedLevel = level;
        }

        internal void AddWaitTime(float seconds)
        {
            if (seconds > 0f)
                WaitSeconds += seconds;
        }

        // NOTE: Includes the hidden status – for logs only, never for player-facing text.
        public override string ToString() => $"{Name} #{Id} ({Status})";
    }
}