// The rent: added when a shift ends, paid at the PC. Unpaid rent stays and adds up, and ordering is blocked until it's paid.
using Hafaka.Core;
using Hafaka.Shifts;
using UnityEngine;

namespace Hafaka.Economy
{
    public class RentLedger : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private WorkDayLedger ledger;

        // NOTE: Everything still owed, older unpaid rent included.
        public int Outstanding { get; private set; }
        public bool IsDue => Outstanding > 0;

        private void Awake()
        {
            if (!wallet || !ledger)
                Debug.LogError("[RentLedger] Wallet and Ledger must be assigned.", this);
        }

        private void OnEnable()
        {
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnDayPhaseChanged.AddListener(HandleDayPhaseChanged);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnDayPhaseChanged.RemoveListener(HandleDayPhaseChanged);
        }

        // NOTE: All or nothing. Shows up under "Loss" in the day summary.
        public bool TryPay()
        {
            if (!IsDue || !wallet.TrySpend(Outstanding))
                return false;
            ledger.RecordExpense(Outstanding);
            SetOutstanding(0);
            return true;
        }

        private void HandleDayPhaseChanged(int day, DayPhase phase)
        {
            if (phase == DayPhase.AfterHours)
                SetOutstanding(Outstanding + GameConfig.Shifts.GetDay(day).Rent);
        }

        private void SetOutstanding(int amount)
        {
            if (amount == Outstanding)
                return;
            Outstanding = amount;
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnRentChanged.Invoke(amount);
        }
    }
}