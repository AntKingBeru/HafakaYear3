// The supplier's visit at the back of the kiosk: hands over the new code word and sells stock for the next cycle.
using System.Collections.Generic;
using Hafaka.CodeWords;
using Hafaka.Core;
using Hafaka.Economy;
using Hafaka.Items;
using Hafaka.Storage;
using UnityEngine;

namespace Hafaka.Supplier
{
    public class SupplierService : MonoBehaviour
    {
        [SerializeField] private CodeWordLedger codeWords;
        [SerializeField] private Wallet wallet;
        [Tooltip("The backroom shelf deliveries appear on.")]
        [SerializeField] private DeliveryZone deliveryZone;

        private readonly List<ItemDefinition> _order = new();

        public bool IsVisiting { get; private set; }
        public IReadOnlyList<ItemDefinition> CurrentOrder => _order;
        public string CodeWord => codeWords ? codeWords.CurrentWord : null;

        // NOTE: Backroom slots left after the items already ordered this visit.
        public int RemainingDeliverySpace => deliveryZone ? deliveryZone.FreeSpace - _order.Count : int.MaxValue;

        private void Awake()
        {
            if (!deliveryZone)
                Debug.LogWarning("[SupplierService] No DeliveryZone – ordered items won't appear in the kiosk.", this);
        }

        // NOTE: Called by ShiftCycleController at the start of each work day.
        public void BeginVisit()
        {
            IsVisiting = true;
            _order.Clear();
            codeWords.IssueNewWord(); // NOTE: Word is issued BEFORE the arrival event, so the screen can show it.
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSupplierArrived.Invoke();
        }

        // NOTE: Checks everything BEFORE money changes hands, so the player never pays for items that can't arrive.
        public OrderCheck CheckOrder(ItemDefinition item, int quantity)
        {
            if (!IsVisiting)
                return OrderCheck.SupplierNotHere;
            if (!item || quantity <= 0)
                return OrderCheck.InvalidOrder;
            if (!item.Prefab)
                return OrderCheck.NoPrefab;
            if (item.Cost * quantity > wallet.Balance)
                return OrderCheck.NotEnoughMoney;
            if (quantity > RemainingDeliverySpace)
                return OrderCheck.NoRoomInBackroom;
            return OrderCheck.Ok;
        }

        // NOTE: Pays immediately; the items are delivered when the visit ends.
        public bool TryOrder(ItemDefinition item, int quantity)
        {
            if (CheckOrder(item, quantity) != OrderCheck.Ok)
                return false;

            int total = item.Cost * quantity;
            if (!wallet.TrySpend(total))
                return false;

            for (var i = 0; i < quantity; i++) _order.Add(item);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSupplyPurchased.Invoke(item, quantity, total);
            return true;
        }

        // NOTE: The supplier screen's "Done" button calls this (Phase 3). Delivers the order and starts the day shift.
        public void FinishVisit()
        {
            if (!IsVisiting)
                return;
            IsVisiting = false;

            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnSupplyDelivered.Invoke(_order.ToArray());
            relay.OnSupplierVisitFinished.Invoke();
        }
    }
}