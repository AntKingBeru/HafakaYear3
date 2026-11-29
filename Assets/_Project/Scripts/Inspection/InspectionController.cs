// Runs the inspector's visit. The real inspection event comes later; for now it announces itself and can auto-complete.
using System.Collections;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Inspection
{
    public class InspectionController : MonoBehaviour
    {
        public bool IsInspecting { get; private set; }

        public void Begin()
        {
            if (IsInspecting)
                return;
            IsInspecting = true;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnInspectorArrived.Invoke();

            // NOTE: Deferred a frame so ShiftRunner finishes its own logic before the shift ends.
            if (GameConfig.DebugOptions.AutoCompleteInspection)
                StartCoroutine(CompleteNextFrame());
        }

        // NOTE: The future inspection event calls this when it's resolved. Ends the current shift early.
        public void Complete()
        {
            if (!IsInspecting)
                return;
            IsInspecting = false;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnInspectionCompleted.Invoke();
        }

        private IEnumerator CompleteNextFrame()
        {
            yield return null;
            Complete();
        }
    }
}