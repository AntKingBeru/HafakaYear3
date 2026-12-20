// The outcome of one hacking level: who it was for, which level, how many patterns were solved out of how many, passed or not.
using Hafaka.Customers;

namespace Hafaka.MiniGame
{
    public readonly struct MiniGameResult
    {
        public readonly CustomerData Customer; // NOTE: Null for test runs.
        public readonly RevealTier Level;
        public readonly int Score; // NOTE: Patterns solved this level.
        public readonly int Required; // NOTE: Patterns needed to pass it.
        public readonly bool Passed;

        public MiniGameResult(CustomerData customer, RevealTier level, int score, int required, bool passed)
        {
            Customer = customer;
            Level = level;
            Score = score;
            Required = required;
            Passed = passed;
        }
    }
}