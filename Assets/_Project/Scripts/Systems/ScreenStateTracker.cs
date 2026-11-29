using System.Collections.Generic;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Systems
{
    public class ScreenStateTracker : MonoBehaviour
    {
        // NOTE: Each open screen registers itself; time/cursor/player resume only when ALL are closed.
        private readonly HashSet<Object> _openScreens = new();
        
        public bool IsAnyOpen => _openScreens.Count > 0;
        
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
        
        private void Broadcast()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnScreenStateChanged.Invoke(IsAnyOpen);
        }
    }
}