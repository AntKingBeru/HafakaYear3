// A sliding panel, hatch or door over a hiding spot. Interact to open/close; it moves between its closed pose and an open offset.
using Hafaka.Core;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Storage
{
    public class StorageCover : Interactable
    {
        [Tooltip("The hiding spot this covers.")]
        [SerializeField] private PlacementSpot spot;
        [Tooltip("The part that moves (its pivot is the hinge for trapdoors). Defaults to this transform.")]
        [SerializeField] private Transform movingPart;
        [Tooltip("Open position relative to closed, in metres. Sliding panel: e.g. X 0.8. Trapdoor: leave at 0.")]
        [SerializeField] private Vector3 openPositionOffset;
        [Tooltip("Open rotation relative to closed, in degrees. Trapdoor: e.g. X -100. Sliding panel: leave at 0.")]
        [SerializeField] private Vector3 openRotationOffset;
        [SerializeField] private bool startsOpen;

        private Vector3 _closedPosition;
        private Quaternion _closedRotation;
        private float _openAmount; // NOTE: Animation progress: 0 = closed, 1 = open.

        // NOTE: Flips the moment the player interacts – the motion is only visual.
        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (!movingPart)
                movingPart = transform;
            // NOTE: The pose in the scene is the CLOSED pose.
            _closedPosition = movingPart.localPosition;
            _closedRotation = movingPart.localRotation;
            IsOpen = startsOpen;
            _openAmount = startsOpen ? 1f : 0f;
            ApplyPose();
        }

        protected override void Reset()
        {
            base.Reset();
            spot = GetComponentInParent<PlacementSpot>();
        }

        // NOTE: Works with or without an item in hand.
        public override bool CanInteract(ItemHolder holder) => holder;

        public override void Interact(ItemHolder holder)
        {
            if (CanInteract(holder))
                SetOpen(!IsOpen);
        }

        public void SetOpen(bool open)
        {
            if (IsOpen == open)
                return;
            IsOpen = open;
            if (spot && GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnSpotAccessChanged.Invoke(spot, open);
        }

        private void Update()
        {
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(_openAmount, target))
                return;

            _openAmount = Mathf.MoveTowards(_openAmount, target, Time.deltaTime / GameConfig.Storage.CoverAnimationSeconds);
            ApplyPose();
        }

        private void ApplyPose()
        {
            float t = Mathf.SmoothStep(0f, 1f, _openAmount);
            movingPart.localPosition = _closedPosition + openPositionOffset * t;
            movingPart.localRotation = _closedRotation * Quaternion.Euler(openRotationOffset * t);
        }
    }
}