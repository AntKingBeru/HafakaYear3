using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Interactions
{
    public class InteractionTargetFinder : MonoBehaviour
    {
        private const int MaxHits = 8; // NOTE: Raycast buffer size; hits beyond this are ignored.

        [Tooltip("Usually the camera. The ray starts here and goes forward.")]
        [SerializeField] private Transform rayOrigin;
        [SerializeField] private ItemHolder holder;

        private readonly RaycastHit[] _hits = new RaycastHit[MaxHits];
        private readonly Interactable[] _candidates = new Interactable[MaxHits]; // NOTE: Valid targets hit this frame.
        private readonly float[] _candidateDistances = new float[MaxHits];

        // NOTE: What PlayerInteractor acts on when Interact is pressed. Null = nothing targeted.
        public Interactable CurrentTarget { get; private set; }

        private void Reset()
        {
            holder = GetComponent<ItemHolder>();
            Camera cam = GetComponentInChildren<Camera>();
            if (cam)
                rayOrigin = cam.transform;
        }

        private void Update() => SetTarget(FindTarget());

        // NOTE: Clears the highlight when a screen opens (PlayerControlGate disables this component).
        private void OnDisable() => SetTarget(null);

        // NOTE: Nearest valid Interactable not hidden behind a solid non-interactable collider (triggers never block).
        // If that target defers to another valid hit (a spot and the item stored in it), the other one wins.
        private Interactable FindTarget()
        {
            if (!rayOrigin)
                return null;

            GameConfig.InteractionConfig config = GameConfig.Interaction;
            int hitCount = Physics.RaycastNonAlloc(rayOrigin.position, rayOrigin.forward, _hits,
                config.Range, config.InteractionMask, QueryTriggerInteraction.Collide);

            int candidateCount = 0;
            int nearest = -1;
            float blockDistance = float.MaxValue;

            for (var i = 0; i < hitCount; i++)
            {
                RaycastHit hit = _hits[i];
                Interactable candidate = hit.collider.GetComponentInParent<Interactable>();

                if (candidate && candidate.CanInteract(holder))
                {
                    _candidates[candidateCount] = candidate;
                    _candidateDistances[candidateCount] = hit.distance;
                    if (nearest < 0 || hit.distance < _candidateDistances[nearest])
                        nearest = candidateCount;
                    candidateCount++;
                }
                else if (!hit.collider.isTrigger && hit.distance < blockDistance)
                {
                    blockDistance = hit.distance;
                }
            }

            Interactable result = null;
            if (nearest >= 0 && _candidateDistances[nearest] <= blockDistance)
            {
                result = _candidates[nearest];
                int preferred = -1;
                for (var i = 0; i < candidateCount; i++)
                {
                    if (i == nearest || _candidateDistances[i] > blockDistance)
                        continue;
                    if (!result.DefersTo(_candidates[i]))
                        continue;
                    if (preferred < 0 || _candidateDistances[i] < _candidateDistances[preferred])
                        preferred = i;
                }
                if (preferred >= 0)
                    result = _candidates[preferred];
            }

            // NOTE: Don't hold references to objects that may be destroyed before the next frame.
            System.Array.Clear(_candidates, 0, candidateCount);
            return result;
        }

        private void SetTarget(Interactable newTarget)
        {
            if (newTarget == CurrentTarget)
                return;

            if (CurrentTarget)
                CurrentTarget.SetFocused(false);
            CurrentTarget = newTarget;
            if (CurrentTarget)
                CurrentTarget.SetFocused(true);

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnInteractionTargetChanged.Invoke(CurrentTarget);
        }
    }
}