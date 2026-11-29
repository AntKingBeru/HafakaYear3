using System.Collections.Generic;
using System.Linq;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Systems
{
    [DefaultExecutionOrder(-99)] // NOTE: Right after GameConfig (-101) and GameEventsRelay (-100).
    [DisallowMultipleComponent]
    public class ScreenStateTracker : MonoBehaviour
    {
        public static ScreenStateTracker Instance { get; private set; }

        // NOTE: Usage: if (ScreenStateTracker.TryGet(out var screens)) screens.Open(this);
        public static bool TryGet(out ScreenStateTracker tracker)
        {
            tracker = Instance;
            return tracker;
        }

        // NOTE: Each open screen registers itself; time/cursor/player resume only when ALL are closed.
        private readonly HashSet<Object> _openScreens = new();

        public bool IsAnyOpen => _openScreens.Count > 0;

        private void Awake()
        {
            // NOTE: A second tracker would split the screens between two lists – exactly the stuck-cursor bug.
            if (Instance && Instance != this)
            {
                Debug.LogError($"[ScreenStateTracker] Second tracker on {name} removed – keep only the one on Systems.", this);
                Destroy(this);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // NOTE: Initial broadcast so cursor, player gate and clock start in sync.
        private void Start() => Broadcast();

        public void Open(Object owner)
        {
            if (!owner)
                return;
            bool wasAnyOpen = IsAnyOpen;
            if (_openScreens.Add(owner) && !wasAnyOpen)
                Broadcast();
        }

        // NOTE: ReferenceEquals so a screen whose object was destroyed can still be closed.
        public void Close(Object owner)
        {
            if (ReferenceEquals(owner, null))
                return;
            if (_openScreens.Remove(owner) && !IsAnyOpen)
                Broadcast();
        }

        // NOTE: Debug aid – component ⋮ menu in Play Mode.
        [ContextMenu("Log open screens")]
        private void LogOpenScreens()
        {
            var names = _openScreens.Select(owner => owner ? owner.ToString() : "(destroyed)").ToList();
            Debug.Log($"[ScreenStateTracker] Open: {(names.Count > 0 ? string.Join(", ", names) : "none")}", this);
        }

        private void Broadcast()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnScreenStateChanged.Invoke(IsAnyOpen);
        }
    }
}