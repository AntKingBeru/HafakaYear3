// Finds the shortest A-to-B route through a pattern (breadth-first search): proves a pattern is solvable and previews it.
using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public static class GridPatternSolver
    {
        private static readonly Vector2Int[] Steps = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

        public static List<Vector2Int> FindShortestPath(GridPattern pattern)
        {
            if (!pattern || !pattern.HasValidEndpoints)
                return null;

            var cameFrom = new Dictionary<Vector2Int, Vector2Int> { [pattern.Start] = pattern.Start };
            var frontier = new Queue<Vector2Int>();
            frontier.Enqueue(pattern.Start);

            while (frontier.Count > 0)
            {
                Vector2Int cell = frontier.Dequeue();
                if (cell == pattern.End)
                    return Rebuild(cameFrom, pattern.Start, pattern.End);

                foreach (var step in Steps)
                {
                    Vector2Int next = cell + step;
                    if (cameFrom.ContainsKey(next) || !pattern.CanMove(cell, next))
                        continue;
                    cameFrom[next] = cell;
                    frontier.Enqueue(next);
                }
            }

            return null;
        }
        
        public static bool IsSolvable(GridPattern pattern) => FindShortestPath(pattern) != null;

        private static List<Vector2Int> Rebuild(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start,
            Vector2Int end)
        {
            var path = new List<Vector2Int> { end };
            Vector2Int cell = end;
            while (cell != start)
            {
                cell = cameFrom[cell];
                path.Add(cell);
            }
            
            path.Reverse();
            return path;
        }
    }
}