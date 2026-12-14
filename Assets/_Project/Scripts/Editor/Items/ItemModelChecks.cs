using Hafaka.Interactions;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.EditorTools
{
    public static class ItemModelChecks
    {
        public static string FindProblem(ItemModelSource source)
        {
            if (source == null)
                return "No 3D object settings.";
            if (source.Kind == ItemModelKind.Primitive)
                return null;

            Object model = source.Model;
            if (!model)
                return "Pick a model – drag an imported model (FBX / OBJ / Blend) or a single mesh into the Model box.";
            if (model is Mesh)
                return null;
            if (model is not GameObject gameObject)
                return $"{model.name} isn't a 3D model or a mesh.";

            if (gameObject.GetComponentInChildren<PickupItem>(true))
                return $"{gameObject.name} is already an item prefab – pick the model the artists gave you instead.";
            if (!gameObject.GetComponentInChildren<MeshFilter>(true) && !gameObject.GetComponentInChildren<SkinnedMeshRenderer>(true))
                return $"{gameObject.name} has no mesh to show.";
            return null;
        }
    }
}