// The PC in the kiosk: looking at it and pressing the primary button asks to use it.
using Hafaka.Core;
using Hafaka.Interactions;

namespace Hafaka.Pc
{
    public class PcTerminal : Interactable
    {
        // NOTE: Works with or without an item in hand.
        public override bool CanInteract(ItemHolder holder) => holder;

        public override void Interact(ItemHolder holder)
        {
            if (CanInteract(holder) && GameEventsRelay.TryGet(out var relay))
                relay.OnPcUseRequested.Invoke();
        }
    }
}