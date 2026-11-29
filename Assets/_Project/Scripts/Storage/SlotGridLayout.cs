// How a multi-item spot arranges its slots: a centred grid on the anchor's local X (sideways) and Z (depth).
using System;
using UnityEngine;

namespace Hafaka.Storage
{
    [Serializable]
    public class SlotGridLayout
    {
        [Tooltip("Slots per row.")]
        [SerializeField, Min(1)] private int columns = 3;
        [Tooltip("Gap between slots in metres. X = sideways, Y = depth.")]
        [SerializeField] private Vector2 spacing = new(0.3f, 0.3f);

        // NOTE: Centred on the anchor, so designers only position and rotate the spot itself.
        public Vector3 GetLocalPosition(int index, int capacity)
        {
            int cols = Mathf.Max(1, columns);
            int usedColumns = Mathf.Min(cols, capacity);
            int rows = Mathf.CeilToInt(capacity / (float)cols);
            int column = index % cols;
            int row = index / cols;

            return new Vector3((column - (usedColumns - 1) * 0.5f) * spacing.x, 0f,
                (row - (rows - 1) * 0.5f) * spacing.y);
        }
    }
}