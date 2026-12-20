// Holds the first work day until every registered blocker (each UI view, until its panel has loaded) is ready, so the
// one-shot start events – supplier arrival, first code word, first phase – are never raised before anyone listens.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Core
{
    public static class StartupGate
    {
        private static readonly HashSet<Object> Blockers = new();

        // NOTE: Call BEFORE whatever will later release it (a callback may fire immediately).
        public static void Block(Object owner)
        {
            if (owner)
                Blockers.Add(owner);
        }

        // NOTE: ReferenceEquals so an owner that's being destroyed can still release.
        public static void Release(Object owner)
        {
            if (!ReferenceEquals(owner, null))
                Blockers.Remove(owner);
        }

        // NOTE: Destroyed owners (old scene) never block.
        public static bool IsOpen
        {
            get
            {
                Blockers.RemoveWhere(owner => !owner);
                return Blockers.Count == 0;
            }
        }

        // NOTE: For the timeout warning – which objects never got ready.
        public static string DescribeBlockers()
        {
            var names = Blockers.Select(owner => owner ? owner.ToString() : "(destroyed)").ToList();
            return string.Join(", ", names);
        }

        // NOTE: Clears leftovers when "Enter Play Mode Options" has domain reload turned off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => Blockers.Clear();
    }
}