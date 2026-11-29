// Shows what's under the crosshair: name and sale value for items and which button does what,
// including "Talk" on the customer.
using Hafaka.Core;
using Hafaka.Interactions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class InteractionPromptHud : UIView
    {
        private const string WarningClass = "banned";

        [Tooltip("The player's PlayerInteractor – supplies the hands and the key each target uses.")]
        [SerializeField] private PlayerInteractor interactor;

        private VisualElement _prompt;
        private Label _titleLabel;
        private Label _detailLabel;
        private Label _actionLabel;
        private Interactable _target; // NOTE: Last target reported by InteractionTargetFinder (null = nothing).

        private void Awake()
        {
            if (!interactor)
                Debug.LogError("[InteractionPromptHud] Interactor (the player's PlayerInteractor) is not assigned.", this);
        }

        protected override void Bind()
        {
            _prompt = Find<VisualElement>("prompt");
            _titleLabel = Find<Label>("prompt-title");
            _detailLabel = Find<Label>("prompt-detail");
            _actionLabel = Find<Label>("prompt-action");
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnInteractionTargetChanged.AddListener(HandleTargetChanged);
            relay.OnItemPickedUp.AddListener(HandleItemChanged);
            relay.OnItemRemoved.AddListener(HandleItemChanged);
            relay.OnItemPlaced.AddListener(HandleItemPlaced);
            relay.OnSpotAccessChanged.AddListener(HandleSpotAccessChanged);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnInteractionTargetChanged.RemoveListener(HandleTargetChanged);
            relay.OnItemPickedUp.RemoveListener(HandleItemChanged);
            relay.OnItemRemoved.RemoveListener(HandleItemChanged);
            relay.OnItemPlaced.RemoveListener(HandleItemPlaced);
            relay.OnSpotAccessChanged.RemoveListener(HandleSpotAccessChanged);
        }

        protected override void OnBound() => Redraw();

        private void HandleTargetChanged(Interactable target)
        {
            _target = target;
            Redraw();
        }

        // NOTE: The target can stay the same while what it offers changes (cover opened, hands filled or emptied).
        private void HandleItemChanged(PickupItem item) => Redraw();
        private void HandleItemPlaced(PickupItem item, PlacementSpot spot) => Redraw();
        private void HandleSpotAccessChanged(PlacementSpot spot, bool isOpen) => Redraw();

        private void Redraw()
        {
            ItemHolder holder = interactor ? interactor.Holder : null;

            // NOTE: CanInteract also hides the one-frame-stale prompt right after a pick-up, before the finder updates.
            if (!_target || !holder || !_target.CanInteract(holder))
            {
                SetShown(_prompt, false);
                return;
            }

            InteractionPromptInfo info = InteractionPromptFormatter.Describe(_target, holder);
            _titleLabel.text = info.Title;
            _titleLabel.EnableInClassList(WarningClass, info.IsWarning);
            _detailLabel.text = info.Detail ?? string.Empty;
            SetShown(_detailLabel, !string.IsNullOrEmpty(info.Detail));
            _actionLabel.text = $"[{GetBindingText(_target.RequiredInput)}] {info.Action}";
            SetShown(_prompt, true);
        }

        // NOTE: An action with several bindings (keyboard + gamepad) shows them all, joined by " | ".
        private string GetBindingText(InteractionInput input)
        {
            InputAction action = interactor.GetAction(input);
            return action != null ? action.GetBindingDisplayString() : "?";
        }
    }
}