using System.Collections.Generic;
using Hafaka.MiniGame;
using Hafaka.UI.GridBoard;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    [CustomEditor(typeof(GridPattern))]
    public class GridPatternEditor : Editor
    {
        private enum PaintTool { Borders, PlaceA, PlaceB }
        
        private const string StartProperty = "start";
        private const string EndProperty = "end";
        private const string VerticalWallsProperty = "verticalWalls";
        private const string HorizontalWallsProperty = "horizontalWalls";

        private const float BoardSide = 320f;
        private static readonly Color SolutionColor = new(0.35f, 0.75f, 1f, 0.35f);

        private readonly List<(ToolbarToggle toggle, PaintTool tool)> _tools = new();
        private PaintTool _tool = PaintTool.Borders;
        private bool _showSolution = true;
        private Label _title;
        private Label _stats;
        private VisualElement _warnings;
        private GridBoardElement _board;

        public override VisualElement CreateInspectorGUI()
        {
            _tools.Clear();
            var root = new VisualElement();

            _title = DataStudioStyles.Title(string.Empty);
            root.Add(_title);
            root.Add(new PropertyField(serializedObject.FindProperty(DataCollectionDefinition.NameProperty), "Pattern Name")
                { tooltip = "Only for the team – players never see it." });
            root.Add(new HelpBox(
                "Pick a tool, then click the grid. Borders: click near the line between two cells to block it (red) or open it. " +
                "Place A / Place B: click a cell. The faint blue line is the shortest solution.", HelpBoxMessageType.Info));

            root.Add(BuildToolBar());
            root.Add(BuildBoard());
            root.Add(BuildActions());

            _stats = DataStudioStyles.Note(string.Empty, DataStudioStyles.Muted);
            root.Add(_stats);
            _warnings = new VisualElement();
            root.Add(_warnings);
            root.Add(new Button(RenameFileToMatch) { text = "Rename file to match name" });
            
            root.TrackSerializedObjectValue(serializedObject, _ => Refresh());
            Refresh();
            return root;
        }

        private VisualElement BuildToolBar()
        {
            var bar = new Toolbar();
            AddTool(bar, PaintTool.Borders, "Borders", "Click near the line between two cells to block / open it.");
            AddTool(bar, PaintTool.PlaceA, "Place A (start)", "Click a cell to put the start there.");
            AddTool(bar, PaintTool.PlaceB, "Place B (end)", "Click a cell to put the end there.");
            SelectTool(_tool);
            return bar;
        }

        private void AddTool(Toolbar bar, PaintTool tool, string text, string tooltip)
        {
            var toggle = new ToolbarToggle { text = text, tooltip = tooltip };
            toggle.RegisterValueChangedCallback(_ => SelectTool(tool));
            _tools.Add((toggle, tool));
            bar.Add(toggle);
        }

        // NOTE: Tools act like radio buttons – clicking the active one keeps it selected.
        private void SelectTool(PaintTool tool)
        {
            _tool = tool;
            foreach ((ToolbarToggle toggle, PaintTool candidate) in _tools)
                toggle.SetValueWithoutNotify(candidate == tool);
        }

        private VisualElement BuildBoard()
        {
            _board = new GridBoardElement
            {
                PathColor = SolutionColor,
                style =
                {
                    width = BoardSide,
                    height = BoardSide,
                    marginTop = 6,
                    marginBottom = 6,
                    alignSelf = Align.Center
                }
            };
            _board.RegisterCallback<PointerDownEvent>(OnBoardPointerDown);
            return _board;
        }

        private VisualElement BuildActions()
        {
            var row = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };

            var showSolution = new Toggle("Show solution") { value = _showSolution };
            showSolution.RegisterValueChangedCallback(evt =>
            {
                _showSolution = evt.newValue;
                Refresh();
            });
            row.Add(showSolution);
            row.Add(new Button(SwapEndpoints) { text = "Swap A and B" });
            row.Add(new Button(ClearBorders) { text = "Clear all borders" });
            return row;
        }

        private void OnBoardPointerDown(PointerDownEvent evt)
        {
            if (evt.button != 0)
                return;
            GridBoardLayout layout = _board.Layout;
            Vector2 point = evt.localPosition;

            if (_tool == PaintTool.Borders)
            {
                if (layout.TryGetNearestInnerBorder(point, out Vector2Int cell, out Vector2Int neighbour))
                    ToggleBorder(cell, neighbour);
            }
            else
            {
                if (layout.TryGetCell(point, out Vector2Int clicked))
                    PlaceEndpoint(_tool == PaintTool.PlaceA, clicked);
            }
            evt.StopPropagation();
        }

        private void ToggleBorder(Vector2Int a, Vector2Int b)
        {
            serializedObject.Update();
            bool sideBySide = a.y == b.y;
            SerializedProperty walls = serializedObject.FindProperty(sideBySide ? VerticalWallsProperty : HorizontalWallsProperty);
            if (walls == null)
                return;
            
            if (walls.arraySize != GridPattern.WallsPerAxis)
                walls.arraySize = GridPattern.WallsPerAxis;

            int index = sideBySide ? GridPattern.VerticalWallIndex(Mathf.Min(a.x, b.x), a.y)
                                   : GridPattern.HorizontalWallIndex(a.x, Mathf.Min(a.y, b.y));
            SerializedProperty wall = walls.GetArrayElementAtIndex(index);
            wall.boolValue = !wall.boolValue;
            serializedObject.ApplyModifiedProperties();
            Refresh();
        }
        
        private void PlaceEndpoint(bool isStart, Vector2Int cell)
        {
            serializedObject.Update();
            SerializedProperty moving = serializedObject.FindProperty(isStart ? StartProperty : EndProperty);
            SerializedProperty other = serializedObject.FindProperty(isStart ? EndProperty : StartProperty);
            if (moving.vector2IntValue == cell)
                return;

            if (other.vector2IntValue == cell)
                other.vector2IntValue = moving.vector2IntValue;
            moving.vector2IntValue = cell;
            serializedObject.ApplyModifiedProperties();
            Refresh();
        }

        private void SwapEndpoints()
        {
            serializedObject.Update();
            SerializedProperty start = serializedObject.FindProperty(StartProperty);
            SerializedProperty end = serializedObject.FindProperty(EndProperty);
            (start.vector2IntValue, end.vector2IntValue) = (end.vector2IntValue, start.vector2IntValue);
            serializedObject.ApplyModifiedProperties();
            Refresh();
        }

        // NOTE: No confirm dialog – Ctrl+Z brings the borders back.
        private void ClearBorders()
        {
            serializedObject.Update();
            foreach (var propertyName in new[] { VerticalWallsProperty, HorizontalWallsProperty })
            {
                SerializedProperty walls = serializedObject.FindProperty(propertyName);
                if (walls == null)
                    continue;
                for (var i = 0; i < walls.arraySize; i++)
                    walls.GetArrayElementAtIndex(i).boolValue = false;
            }
            serializedObject.ApplyModifiedProperties();
            Refresh();
        }

        private void Refresh()
        {
            serializedObject.Update();
            var pattern = target as GridPattern;
            if (!pattern)
                return;

            List<Vector2Int> solution = GridPatternSolver.FindShortestPath(pattern);
            _title.text = pattern.DisplayName;
            _board.SetState(pattern, _showSolution ? solution : null);
            _stats.text = solution != null
                ? $"{pattern.WallCount} red borders · shortest route {solution.Count - 1} steps"
                : $"{pattern.WallCount} red borders";

            _warnings.Clear();
            if (!pattern.HasValidEndpoints)
                AddWarning("A and B must be on different cells.");
            else if (solution == null)
                AddWarning("B can't be reached from A – the game skips this pattern. Open a red border.");
            else if (solution.Count - 1 <= 1)
                AddWarning("A and B are next to each other – this pattern is solved instantly.");
        }

        private void AddWarning(string text) =>
            _warnings.Add(DataStudioStyles.Note($"⚠ {text}", DataStudioStyles.WarningAmber));

        private void RenameFileToMatch()
        {
            serializedObject.Update();
            DataAssetFactory.RenameToMatch(target, DataCollectionRegistry.Patterns.AssetNamePrefix,
                serializedObject.FindProperty(DataCollectionDefinition.NameProperty).stringValue);
        }
    }
}