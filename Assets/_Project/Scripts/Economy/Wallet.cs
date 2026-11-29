using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Economy
{
    public class Wallet : MonoBehaviour
    {
        public int Balance { get; private set; }
        
        private void Awake() => Balance = GameConfig.Economy.StartingMoney;
        
        private void Start() => RaiseChanged();
        
        public void Add(int amount)
        {
            if (amount <= 0)
                return;
            Balance += amount;
            RaiseChanged();
        }
        
        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Balance)
                return false;
            Balance -= amount;
            RaiseChanged();
            return true;
        }
        
        private void RaiseChanged()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMoneyChanged.Invoke(Balance);
        }
    }
}