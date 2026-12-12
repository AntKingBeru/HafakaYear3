using System.Collections.Generic;
using Hafaka.MiniGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.GridBoard
{
    public static class GridBoardPainter
    {
        public static readonly Color BoardColor = new(0.12f, 0.12f, 0.15f);
        public static readonly Color GridLineColor = new(0.35f, 0.35f, 0.42f);
        public static readonly Color WallColor = new(0.95f, 0.25f, 0.25f);
        public static readonly Color StartColor = new(0.3f, 0.85f, 0.4f);
        public static readonly Color EndColor = new(1f, 0.8f, 0.2f);
        public static readonly Color PathColor = new(0.35f, 0.75f, 1f);

        public static void Draw(Painter2D painter, GridBoardLayout layout, GridPattern pattern,
            IReadOnlyList<Vector2Int> path, Color pathColor)
        {
            if (!(layout.CellSize > 0f))
                return;
            
            float cell = layout.CellSize;

            FillSquare(painter, layout.Origin, layout.BoardSize, BoardColor);
            DrawGridLines(painter, layout, Mathf.Max(1f, cell * 0.02f));
            
            if (!pattern)
                return;
            
            DrawDot(painter, layout.CellCenter(pattern.Start), cell * 0.28f, StartColor);
            DrawDot(painter, layout.CellCenter(pattern.End), cell * 0.28f, EndColor);
            DrawPath(painter, layout, path, pathColor, cell * 0.22f);
            DrawWalls(painter, layout, pattern, Mathf.Max(3f, cell * 0.08f));
        }
        
        private static void FillSquare(Painter2D painter, Vector2 origin, float size, Color color)
        {
            painter.fillColor = color;
            painter.BeginPath();
            painter.MoveTo(origin);
            painter.LineTo(origin + new Vector2(size, 0f));
            painter.LineTo(origin + new Vector2(size, size));
            painter.LineTo(origin + new Vector2(0f, size));
            painter.ClosePath();
            painter.Fill();
        }

        private static void DrawGridLines(Painter2D painter, GridBoardLayout layout, float width)
        {
            painter.strokeColor = GridLineColor;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Butt;
            for (var i = 0; i <= GridPattern.Size; i++)
            {
                Line(painter, layout.Corner(i, 0), layout.Corner(i, GridPattern.Size));
                Line(painter, layout.Corner(0, i), layout.Corner(GridPattern.Size, i));
            }
        }

        private static void DrawPath(Painter2D painter, GridBoardLayout layout, IReadOnlyList<Vector2Int> path, Color color, float width)
        {
            if (path == null || path.Count == 0)
                return;
            if (path.Count == 1)
            {
                DrawDot(painter, layout.CellCenter(path[0]), width * 0.5f, color);
                return;
            }

            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            painter.BeginPath();
            painter.MoveTo(layout.CellCenter(path[0]));
            for (var i = 1; i < path.Count; i++)
                painter.LineTo(layout.CellCenter(path[i]));
            painter.Stroke();
        }

        private static void DrawWalls(Painter2D painter, GridBoardLayout layout, GridPattern pattern, float width)
        {
            painter.strokeColor = WallColor;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Round;
            int size = GridPattern.Size;

            for (var y = 0; y < size; y++)
                for (var x = 0; x < size - 1; x++)
                    if (pattern.IsWallBetween(new Vector2Int(x, y), new Vector2Int(x + 1, y)))
                        Line(painter, layout.Corner(x + 1, y), layout.Corner(x + 1, y + 1));

            for (var y = 0; y < size - 1; y++)
                for (var x = 0; x < size; x++)
                    if (pattern.IsWallBetween(new Vector2Int(x, y), new Vector2Int(x, y + 1)))
                        Line(painter, layout.Corner(x, y + 1), layout.Corner(x + 1, y + 1));
        }

        private static void DrawDot(Painter2D painter, Vector2 center, float radius, Color color)
        {
            painter.fillColor = color;
            painter.BeginPath();
            painter.Arc(center, radius, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Fill();
        }

        private static void Line(Painter2D painter, Vector2 from, Vector2 to)
        {
            painter.BeginPath();
            painter.MoveTo(from);
            painter.LineTo(to);
            painter.Stroke();
        }
    }
}