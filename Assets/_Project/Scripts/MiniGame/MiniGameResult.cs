using Hafaka.Customers;

namespace Hafaka.MiniGame
{
    public readonly struct MiniGameResult
    {
        public readonly CustomerData Customer;
        public readonly int Score;
        public readonly RevealTier Tier;

        public MiniGameResult(CustomerData customer, int score, RevealTier tier)
        {
            Customer = customer;
            Score = score;
            Tier = tier;
        }
    }
}