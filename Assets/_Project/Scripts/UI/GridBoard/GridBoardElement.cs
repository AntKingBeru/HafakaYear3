using System.Collections.Generic;
using Hafaka.MiniGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.GridBoard
{
    public class GridBoardElement : VisualElement
    {
        public const string UssClass = "grid-board";

        private GridPattern _pattern;
        private IReadOnlyList<Vector2Int> _path;

        public GridBoardElement()
        {
            AddToClassList(UssClass);
            generateVisualContent += OnGenerateVisualContent;
        }
        
        public Color PathColor { get; set; } = GridBoardPainter.PathColor;
        
        public GridBoardLayout Layout => new(contentRect);
        
        public void SetState(GridPattern pattern, IReadOnlyList<Vector2Int> path)
        {
            _pattern = pattern;
            _path = path;
            MarkDirtyRepaint();
        }

        public void Repaint() => MarkDirtyRepaint();
        
        public bool TryGetCell(Vector2 localPosition, out Vector2Int cell) => Layout.TryGetCell(localPosition, out cell);

        private void OnGenerateVisualContent(MeshGenerationContext context) =>
            GridBoardPainter.Draw(context.painter2D, Layout, _pattern, _path, PathColor);
    }
}