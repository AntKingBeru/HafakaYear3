// The player's line on the current pattern: starts at A, grows one neighboring cell at a time, can't cross red borders,
// and is cut back when dragged over its own cells.
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public class PathTracer
    {
        private readonly List<Vector2Int> _path = new();
        private GridPattern _pattern;
        
        public IReadOnlyList<Vector2Int> Path => _path;
        public Vector2Int Head => _path[^1];
        public bool IsSolved => _pattern && _path.Count > 0 && Head == _pattern.End;

        public void Reset(GridPattern pattern)
        {
            _pattern = pattern;
            _path.Clear();
            if (_pattern)
                _path.Add(pattern.Start);
        }

        public bool TryGrab(Vector2Int cell)
        {
            int index = _path.IndexOf(cell);
            if (index < 0)
                return false;
            Truncate(index);
            return true;
        }

        public bool DragTo(Vector2Int cell)
        {
            if (!_pattern || _path.Count == 0 || !GridPattern.IsInside(cell))
                return false;

            bool changed = false;
            int guard = GridPattern.Size * GridPattern.Size * 2;
            while (Head != cell && !IsSolved && guard-- > 0)
            {
                if (!TryStepToward(cell))
                    break;
                changed = true;
            }

            return changed;
        }

        private bool TryStepToward(Vector2Int target)
        {
            Vector2Int delta = target - Head;
            var alongX = new Vector2Int(System.Math.Sign(delta.x), 0);
            var alongY = new Vector2Int(0, System.Math.Sign(delta.y));
            bool xFirst = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y);

            return TryStep(Head + (xFirst ? alongX : alongY)) ||
                   TryStep(Head + (xFirst ? -alongY : alongX));
        }

        private bool TryStep(Vector2Int next)
        {
            if (next == Head || !_pattern.CanMove(Head, next))
                return false;
            
            int index = _path.IndexOf(next);
            if (index >= 0)
                Truncate(index);
            else
                _path.Add(next);
            
            return true;
        }

        private void Truncate(int lastKeptIndex) =>
            _path.RemoveRange(lastKeptIndex + 1, _path.Count - lastKeptIndex - 1);
    }
}