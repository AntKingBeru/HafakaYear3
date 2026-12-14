using UnityEngine;

namespace Hafaka.EditorTools
{
    public static class ModelBounds
    {
        public static bool TryCalculate(Transform root, out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            Matrix4x4 toRoot = root.worldToLocalMatrix;

            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
                if (filter.sharedMesh)
                    Encapsulate(ref bounds, ref found, filter.sharedMesh.bounds, toRoot * filter.transform.localToWorldMatrix);

            foreach (var skinned in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (skinned.sharedMesh)
                    Encapsulate(ref bounds, ref found, skinned.sharedMesh.bounds, toRoot * skinned.transform.localToWorldMatrix);

            Vector3 size = bounds.size;
            return found && Mathf.Max(size.x, Mathf.Max(size.y, size.z)) > 0f;
        }
        
        private static void Encapsulate(ref Bounds bounds, ref bool found, Bounds local, Matrix4x4 toRoot)
        {
            Vector3 min = local.min, max = local.max;
            for (var i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? min.x : max.x, (i & 2) == 0 ? min.y : max.y, (i & 4) == 0 ? min.z : max.z);
                Vector3 point = toRoot.MultiplyPoint3x4(corner);
                if (!found)
                {
                    bounds = new Bounds(point, Vector3.zero);
                    found = true;
                }
                else bounds.Encapsulate(point);
            }
        }
    }
}