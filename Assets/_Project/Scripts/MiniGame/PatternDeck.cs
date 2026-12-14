using System.Collections.Generic;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public class PatternDeck
    {
        private readonly NoRepeatDeck<GridPattern> _deck;
        
        public PatternDeck(IEnumerable<GridPattern> source)
        {
            var playable = new List<GridPattern>();
            if (source != null)
            {
                foreach (var pattern in source)
                {
                    if (!pattern)
                        continue;
                    if (GridPatternSolver.IsSolvable(pattern))
                        playable.Add(pattern);
                    else
                        Debug.LogWarning($"[PatternDeck] {pattern.name} can't be solved – left out. Fix it in Hafaka → Pattern Studio.", pattern);
                }
            }
            _deck = new NoRepeatDeck<GridPattern>(playable);
        }

        public int Count => _deck.Count;
        
        public GridPattern Draw() => _deck.Draw();
    }
}