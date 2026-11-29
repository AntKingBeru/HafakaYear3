using Hafaka.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Hafaka.Interactions
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Tooltip("Button action for items, spots and covers – <Mouse>/leftButton, no Hold interaction.")]
        [FormerlySerializedAs("interactAction")] // NOTE: Keeps the reference assigned before the rename.
        [SerializeField] private InputActionReference primaryAction;
        [Tooltip("Button action for talking to the customer.")]
        [SerializeField] private InputActionReference secondaryAction;
        [SerializeField] private InteractionTargetFinder targetFinder;
        [SerializeField] private ItemHolder holder;

        // NOTE: The player's hands – read by the interaction prompt HUD.
        public ItemHolder Holder => holder;

        private void Reset()
        {
            targetFinder = GetComponent<InteractionTargetFinder>();
            holder = GetComponent<ItemHolder>();
        }

        private void OnEnable()
        {
            if (!primaryAction.TryEnable(this))
            {
                enabled = false;
                return;
            }
            primaryAction.action.performed += OnPrimaryPerformed;

            // NOTE: Without it, items still work but the customer can't be talked to (TryEnable logs the error).
            if (secondaryAction.TryEnable(this))
                secondaryAction.action.performed += OnSecondaryPerformed;
        }

        private void OnDisable()
        {
            if (primaryAction.IsValid())
                primaryAction.action.performed -= OnPrimaryPerformed;
            if (secondaryAction.IsValid())
                secondaryAction.action.performed -= OnSecondaryPerformed;
        }

        // NOTE: Lets the UI show the right key for a target. Null if that action isn't assigned.
        public InputAction GetAction(InteractionInput input)
        {
            InputActionReference reference = input == InteractionInput.Secondary ? secondaryAction : primaryAction;
            return reference.IsValid() ? reference.action : null;
        }

        private void OnPrimaryPerformed(InputAction.CallbackContext _) => TryInteract(InteractionInput.Primary);
        private void OnSecondaryPerformed(InputAction.CallbackContext _) => TryInteract(InteractionInput.Secondary);

        // NOTE: Interact() re-checks CanInteract itself, so a target that changed since last frame is handled safely.
        private void TryInteract(InteractionInput input)
        {
            if (!targetFinder)
                return;
            Interactable target = targetFinder.CurrentTarget;
            if (target && target.RequiredInput == input)
                target.Interact(holder);
        }
    }
}