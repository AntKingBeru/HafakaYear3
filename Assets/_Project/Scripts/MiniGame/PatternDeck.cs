// Deals mini-game patterns in random order: every playable pattern once per round, never the same one twice in a row.
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public class PatternDeck
    {
        private readonly List<GridPattern> _patterns = new();
        private readonly List<GridPattern> _remaining = new();
        private GridPattern _last;

        public PatternDeck(IEnumerable<GridPattern> source)
        {
            if (source == null)
                return;

            foreach (var pattern in source)
            {
                if (!pattern || _patterns.Contains(pattern))
                    continue;

                if (GridPatternSolver.IsSolvable(pattern))
                    _patterns.Add(pattern);
                else
                    Debug.LogWarning($"[PatternDeck] {pattern.name} can't be solved – left out. Fix it in Hafaka → Pattern Studio.", pattern);
            }
        }
        
        public int Count => _patterns.Count;

        public GridPattern Draw()
        {
            if (_patterns.Count == 0)
                return null;

            if (_remaining.Count == 0)
                Refill();
            
            int top = _remaining.Count - 1;
            _last = _patterns[top];
            _remaining.RemoveAt(top);
            return _last;
        }

        private void Refill()
        {
            _remaining.AddRange(_patterns);
            for (var i = _remaining.Count - 1; i >= 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (_remaining[i], _remaining[j]) = (_remaining[j], _remaining[i]);
            }
            
            int top = _remaining.Count - 1;
            if (top > 0 && _remaining[top] == _last)
                (_remaining[0], _remaining[top]) = (_remaining[top], _remaining[0]);
        }
    }
}