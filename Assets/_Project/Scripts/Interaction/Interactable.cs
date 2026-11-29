using Hafaka.Interactions.Highlighting;
using UnityEngine;

namespace Hafaka.Interactions
{
    public abstract class Interactable : MonoBehaviour
    {
        [Tooltip("Optional visual shown while this is the player's current target.")]
        [SerializeField] private HighlightBase highlight;

        // NOTE: Which button triggers this. PlayerInteractor ignores the other one; the prompt shows this one's binding.
        public virtual InteractionInput RequiredInput => InteractionInput.Primary;

        // NOTE: Asked every frame by InteractionTargetFinder. Return false to make this un-targetable right now.
        public abstract bool CanInteract(ItemHolder holder);

        // NOTE: Called by PlayerInteractor when RequiredInput is pressed while this is the current target.
        public abstract void Interact(ItemHolder holder);

        // NOTE: When the ray hits both this and 'other', return true to let 'other' be the target instead
        // (a spot steps aside for an item stored inside it).
        public virtual bool DefersTo(Interactable other) => false;

        public void SetFocused(bool isFocused)
        {
            if (highlight)
                highlight.SetHighlighted(isFocused);
        }

        protected virtual void Reset() => highlight = GetComponentInChildren<HighlightBase>();
    }
}