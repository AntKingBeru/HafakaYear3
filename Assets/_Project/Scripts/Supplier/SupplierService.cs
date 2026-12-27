// Takes orders after the shift (once the rent is paid) and hands over the delivery at the start of the next day.
using System.Linq;
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Storage;
using Hafaka.Economy;
using UnityEngine;

namespace Hafaka.Supplier
{
    public class SupplierService : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private RentLedger rent;
        [Tooltip("The backroom shelf deliveries appear on.")]
        [SerializeField] private DeliveryZone deliveryZone;

        private readonly List<ItemDefinition> _order = new(); // NOTE: Paid for, arrives tomorrow morning.
        private int _day;

        // NOTE: True after the shift. The rent is a separate check, so the PC can explain which one is in the way.
        public bool IsOpen { get; private set; }
        public IReadOnlyList<ItemDefinition> CurrentOrder => _order;

        // NOTE: Backroom slots left after everything already ordered.
        public int RemainingDeliverySpace =>
            deliveryZone ? Mathf.Max(0, deliveryZone.FreeSpace - _order.Count) : int.MaxValue;

        private void Awake()
        {
            if (!wallet || !rent)
                Debug.LogError("[SupplierService] Wallet and Rent must be assigned.", this);
            if (!deliveryZone)
                Debug.LogWarning("[SupplierService] No DeliveryZone – ordered items won't appear in the kiosk.", this);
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

        // NOTE: The order page only lists items that pass this.
        public bool IsSoldToday(ItemDefinition item) => item && item.AvailableFromDay <= _day;

        // NOTE: Checks everything BEFORE money changes hands, so the player never pays for items that can't arrive.
        public OrderCheck CheckOrder(ItemDefinition item, int quantity)
        {
            if (!IsOpen)
                return OrderCheck.NotOpen;
            if (rent.IsDue)
                return OrderCheck.RentDue;
            if (!item || quantity <= 0)
                return OrderCheck.InvalidOrder;
            if (!IsSoldToday(item))
                return OrderCheck.NotSoldYet;
            if (!item.Prefab)
                return OrderCheck.NoPrefab;
            if (item.Cost * quantity > wallet.Balance)
                return OrderCheck.NotEnoughMoney;
            return quantity > RemainingDeliverySpace ? OrderCheck.NoRoomInBackroom : OrderCheck.Ok;
        }

        // NOTE: Pays immediately; the items arrive tomorrow morning.
        public bool TryOrder(ItemDefinition item, int quantity)
        {
            if (CheckOrder(item, quantity) != OrderCheck.Ok)
                return false;

            var total = item.Cost * quantity;
            if (!wallet.TrySpend(total))
                return false;

            for (var i = 0; i < quantity; i++) _order.Add(item);
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnSupplyPurchased.Invoke(item, quantity, total);
            return true;
        }

        // NOTE: Called by ShiftCycleController at the start of each day: the shift's free items plus yesterday's order.
        public void DeliverForDay(IReadOnlyList<ItemDefinition> presetItems)
        {
            var delivery = new List<ItemDefinition>();
            if (presetItems != null)
                delivery.AddRange(presetItems.Where(item => item));
            delivery.AddRange(_order);
            _order.Clear();

            if (delivery.Count > 0 && GameEventsRelay.TryGet(out var relay))
                relay.OnSupplyDelivered.Invoke(delivery.ToArray());
        }

        private void HandleDayPhaseChanged(int day, DayPhase phase)
        {
            _day = day;
            // NOTE: No orders on the last shift – there's no next morning to deliver them.
            IsOpen = phase == DayPhase.AfterHours && GameConfig.Shifts.HasDay(day + 1);
        }
    }
}