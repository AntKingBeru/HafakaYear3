using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.GridBoard
{
    public class GridDragManipulator : PointerManipulator
    {
        public delegate bool CellLocator(Vector2 localPosition, out Vector2Int cell);

        private readonly CellLocator _locateCell;
        private readonly Func<Vector2Int, bool> _onGrab;
        private readonly Func<Vector2Int, bool> _onDrag;
        private int _pointerId = PointerId.invalidPointerId;
        private Vector2Int _lastCell;

        public GridDragManipulator(CellLocator locateCell, Func<Vector2Int, bool> onGrab, Func<Vector2Int, bool> onDrag)
        {
            _locateCell = locateCell;
            _onGrab = onGrab;
            _onDrag = onDrag;
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        public bool IsDragging => _pointerId != PointerId.invalidPointerId;

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp);
            target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            Stop();
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            target.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }
        
        public void Stop()
        {
            if (!IsDragging)
                return;
            
            int pointerId = _pointerId;
            _pointerId = PointerId.invalidPointerId;
            
            if (target != null && target.HasPointerCapture(pointerId))
                target.ReleasePointer(pointerId);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (IsDragging || !CanStartManipulation(evt))
                return;
            if (!_locateCell(evt.localPosition, out Vector2Int cell) || !_onGrab(cell))
                return;

            _pointerId = evt.pointerId;
            _lastCell = cell;
            target.CapturePointer(_pointerId);
            evt.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;
            
            evt.StopPropagation();
            
            if (!_locateCell(evt.localPosition, out Vector2Int cell) || cell == _lastCell)
                return;

            _lastCell = cell;
            
            if (!_onDrag(cell))
                Stop();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId || !CanStopManipulation(evt))
                return;
            
            Stop();
            evt.StopPropagation();
        }
        
        private void OnPointerCaptureOut(PointerCaptureOutEvent evt) => _pointerId = PointerId.invalidPointerId;
    }
}