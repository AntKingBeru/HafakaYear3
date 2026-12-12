using System.Linq;
using UnityEngine;

namespace Hafaka.MiniGame
{
    [CreateAssetMenu(menuName = "Hafaka/Mini-Game/Grid Pattern", fileName = "Pattern_")]
    public class GridPattern : ScriptableObject
    {
        public const int Size = 4;
        public const int WallsPerAxis = (Size - 1) * Size;
        
        [Tooltip("Only for the team – players never see it.")]
        [SerializeField] private string displayName;
        [SerializeField] private Vector2Int start = new(0, 0);
        [SerializeField] private Vector2Int end = new(Size - 1, Size - 1);
        [SerializeField] private bool[] verticalWalls = new bool[WallsPerAxis];
        [SerializeField] private bool[] horizontalWalls = new bool[WallsPerAxis];
        
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public Vector2Int Start => start;
        public Vector2Int End => end;
        public bool HasValidEndpoints => IsInside(start) && IsInside(end) && start != end;
        public int WallCount => Count(verticalWalls) + Count(horizontalWalls);
        
        public static bool IsInside(Vector2Int cell) => cell.x is >= 0 and < Size && cell.y is >= 0 and < Size;
        
        public static bool AreNeighbours(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;
        
        public static int VerticalWallIndex(int x, int y) => y * (Size - 1) + x;
        
        public static int HorizontalWallIndex(int x, int y) => y * Size + x; 
        
        public bool CanMove(Vector2Int from, Vector2Int to) =>
            IsInside(from) && IsInside(to) && AreNeighbours(from, to) && !IsWallBetween(from, to);

        public bool IsWallBetween(Vector2Int a, Vector2Int b)
        {
            if (a.y == b.y)
                return Get(verticalWalls, VerticalWallIndex(Mathf.Min(a.x, b.x), a.y));
            return Get(horizontalWalls, HorizontalWallIndex(a.x, Mathf.Min(a.y, b.y)));
        }
        
        private void OnValidate()
        {
            if (verticalWalls is not { Length: WallsPerAxis })
                System.Array.Resize(ref verticalWalls, WallsPerAxis);
            if (horizontalWalls is not { Length: WallsPerAxis })
                System.Array.Resize(ref horizontalWalls, WallsPerAxis);
            start = Clamp(start);
            end = Clamp(end);
        }
        
        private static bool Get(bool[] walls, int index) => walls != null && index >= 0 && index < walls.Length && walls[index];

        private static Vector2Int Clamp(Vector2Int cell) =>
            new(Mathf.Clamp(cell.x, 0, Size - 1), Mathf.Clamp(cell.y, 0, Size - 1));
        
        private static int Count(bool[] walls)
        {
            int count = 0;
            if (walls != null)
                count += walls.Count(wall => wall);
            return count;
        }
    }
}