using Hafaka.MiniGame;
using UnityEngine;

namespace Hafaka.UI.GridBoard
{
    public readonly struct GridBoardLayout
    {
        private const float BorderPickTolerance = 0.3f;

        public readonly Vector2 Origin;
        public readonly float CellSize;

        public GridBoardLayout(Rect rect)
        {
            float side = Mathf.Min(rect.width, rect.height);
            if (!(side > 0f))
                side = 0f;

            CellSize = side / GridPattern.Size;
            Origin = side > 0f ? new Vector2(rect.x + (rect.width - side) * 0.5f, rect.y + (rect.height - side) * 0.5f) : Vector2.zero;
        }
        
        public float BoardSize => CellSize * GridPattern.Size;

        public Vector2 CellCenter(Vector2Int cell) => Origin + new Vector2((cell.x + 0.5f) * CellSize, (cell.y + 0.5f) * CellSize);
        
        public Vector2 Corner(int x, int y) => Origin + new Vector2(x * CellSize, y * CellSize);

        public bool TryGetCell(Vector2 point, out Vector2Int cell)
        {
            cell = default;
            if (CellSize <= 0f)
                return false;
            
            Vector2 local = (point - Origin) / CellSize;
            cell = new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.y));
            return GridPattern.IsInside(cell);
        }
        
        public bool TryGetNearestInnerBorder(Vector2 point, out Vector2Int cell, out Vector2Int neighbour)
        {
            neighbour = default;
            if (!TryGetCell(point, out cell))
                return false;

            Vector2 fraction = (point - Origin) / CellSize - cell;
            float left = fraction.x, right = 1f - fraction.x, top = fraction.y, bottom = 1f - fraction.y;
            float nearest = Mathf.Min(Mathf.Min(left, right), Mathf.Min(top, bottom));
            if (nearest > BorderPickTolerance)
                return false;

            Vector2Int step = Mathf.Approximately(nearest, left) ? new Vector2Int(-1, 0)
                : Mathf.Approximately(nearest, right) ? new Vector2Int(1, 0)
                : Mathf.Approximately(nearest, top) ? new Vector2Int(0, -1)
                : new Vector2Int(0, 1);
            neighbour = cell + step;
            return GridPattern.IsInside(neighbour);
        }
    }
}