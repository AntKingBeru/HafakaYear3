using System;
using System.IO;
using Hafaka.Interactions;
using Hafaka.Interactions.Highlighting;
using Hafaka.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hafaka.EditorTools
{
    public static class ItemPrefabBuilder
    {
        private const string InteractableLayerName = "Interactable";
        private const string ModelChildName = "Model";
        private const string HighlightProperty = "highlight";
        private const float MinColliderThickness = 0.01f;
        
        public static PickupItem Build(ItemDefinition item)
        {
            if (!item)
                return null;
            ItemModelSource source = item.ModelSource;
            string problem = ItemModelChecks.FindProblem(source);
            if (problem != null)
            {
                Debug.LogError($"[ItemPrefabBuilder] {item.name}: {problem}", item);
                return null;
            }

            string path = GetPrefabPath(item);
            Scene scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject(item.name);
                SceneManager.MoveGameObjectToScene(root, scene);

                GameObject model = CreateModel(source, scene);
                if (!model)
                {
                    Debug.LogError($"[ItemPrefabBuilder] {item.name}: couldn't create the model.", item);
                    return null;
                }
                model.name = ModelChildName;
                model.transform.SetParent(root.transform, false);

                if (!TryFitModel(root.transform, model.transform, source, out Bounds bounds))
                {
                    Debug.LogError($"[ItemPrefabBuilder] {item.name}: the model has no size – check the mesh.", item);
                    return null;
                }

                DisableModelPhysics(model);
                ApplyMaterialOverride(model, source.MaterialOverride);
                AddItemComponents(root, item, bounds);
                SetLayerRecursively(root, ItemLayer());

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path, out bool success);
                return success && saved ? saved.GetComponent<PickupItem>() : null;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
        
        public static string GetPrefabPath(ItemDefinition item)
        {
            DataAssetFactory.EnsureFolder(EditorDataPaths.GeneratedItemPrefabsFolder);
            if (IsOwnGeneratedPrefab(item))
                return AssetDatabase.GetAssetPath(item.Prefab);
            return AssetDatabase.GenerateUniqueAssetPath($"{EditorDataPaths.GeneratedItemPrefabsFolder}/{item.name}.prefab");
        }

        public static bool IsGenerated(PickupItem prefab) =>
            prefab && AssetDatabase.GetAssetPath(prefab)
                .StartsWith(EditorDataPaths.GeneratedItemPrefabsFolder + "/", StringComparison.Ordinal);

        public static bool IsOwnGeneratedPrefab(ItemDefinition item) =>
            item && IsGenerated(item.Prefab) && item.Prefab.Definition == item;

        private static GameObject CreateModel(ItemModelSource source, Scene scene)
        {
            if (source.Kind == ItemModelKind.Primitive)
                return CreateMeshObject(PrimitiveMesh(source.Primitive), scene);
            if (source.Model is Mesh mesh)
                return CreateMeshObject(mesh, scene);
            if (source.Model is GameObject modelAsset)
                return (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, scene);
            return null;
        }

        private static GameObject CreateMeshObject(Mesh mesh, Scene scene)
        {
            if (!mesh)
                return null;
            var meshObject = new GameObject();
            SceneManager.MoveGameObjectToScene(meshObject, scene);
            meshObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            meshObject.AddComponent<MeshRenderer>().sharedMaterial = DefaultMaterial();
            return meshObject;
        }
        
        private static Mesh PrimitiveMesh(ItemPrimitive primitive)
        {
            string file = primitive switch
            {
                ItemPrimitive.Sphere => "Sphere.fbx",
                ItemPrimitive.Capsule => "Capsule.fbx",
                ItemPrimitive.Cylinder => "Cylinder.fbx",
                _ => "Cube.fbx"
            };
            return Resources.GetBuiltinResource<Mesh>(file);
        }
        
        private static Material DefaultMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(EditorDataPaths.DefaultItemMaterialPath);
            if (material)
                return material;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            material = new Material(shader) { name = "Item_Default" };
            DataAssetFactory.EnsureFolder(Path.GetDirectoryName(EditorDataPaths.DefaultItemMaterialPath)?.Replace('\\', '/'));
            AssetDatabase.CreateAsset(material, EditorDataPaths.DefaultItemMaterialPath);
            return material;
        }
        
        private static bool TryFitModel(Transform root, Transform model, ItemModelSource source, out Bounds bounds)
        {
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.Euler(source.Rotation) * model.localRotation;
            if (!ModelBounds.TryCalculate(root, out bounds))
                return false;

            float longest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            model.localScale *= source.Size / longest;
            if (!ModelBounds.TryCalculate(root, out bounds))
                return false;

            var bottomCentre = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.localPosition -= bottomCentre;
            bounds.center -= bottomCentre;
            return true;
        }
        
        private static void DisableModelPhysics(GameObject model)
        {
            foreach (var collider in model.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
            foreach (var body in model.GetComponentsInChildren<Rigidbody>(true))
            {
                body.isKinematic = true;
                body.detectCollisions = false;
            }
        }

        private static void ApplyMaterialOverride(GameObject model, Material material)
        {
            if (!material)
                return;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                var materials = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (var i = 0; i < materials.Length; i++)
                    materials[i] = material;
                renderer.sharedMaterials = materials;
            }
        }
        
        private static void AddItemComponents(GameObject root, ItemDefinition item, Bounds bounds)
        {
            BoxCollider box = root.AddComponent<BoxCollider>();
            box.center = bounds.center;
            box.size = Vector3.Max(bounds.size, Vector3.one * MinColliderThickness);

            TintHighlight highlight = root.AddComponent<TintHighlight>();
            PickupItem pickup = root.AddComponent<PickupItem>();
            pickup.Bind(item);

            using var serialized = new SerializedObject(pickup);
            SerializedProperty highlightField = serialized.FindProperty(HighlightProperty);
            if (highlightField == null)
                return;
            highlightField.objectReferenceValue = highlight;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int ItemLayer()
        {
            int layer = LayerMask.NameToLayer(InteractableLayerName);
            return layer >= 0 ? layer : 0;
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                child.gameObject.layer = layer;
        }
    }
}