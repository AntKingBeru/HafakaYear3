// Every active PlacementSpot, so systems (customer sight, inspection) can ask "is there a banned item where X can see?".
using System;
using System.Collections.Generic;
using System.Linq;
using Hafaka.Interactions;
using UnityEngine;

namespace Hafaka.Storage
{
    public static class SpotRegistry
    {
        private static readonly List<PlacementSpot> Spots = new();

        public static IReadOnlyList<PlacementSpot> All => Spots;

        // NOTE: Spots register themselves in OnEnable / OnDisable.
        public static void Register(PlacementSpot spot)
        {
            if (spot && !Spots.Contains(spot))
                Spots.Add(spot);
        }

        public static void Unregister(PlacementSpot spot) => Spots.Remove(spot);

        // NOTE: e.g. AnyBannedItem(s => s.IsVisibleToCustomers) for snitching, IsVisibleToInspector for inspections.
        public static bool AnyBannedItem(Predicate<PlacementSpot> where) => Spots.Any(spot => spot && where(spot) && spot.ContainsBannedItem);

        // NOTE: Clears leftovers when "Enter Play Mode Options" has domain reload turned off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => Spots.Clear();
    }
}