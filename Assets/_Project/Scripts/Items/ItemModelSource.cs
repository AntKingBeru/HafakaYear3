using System;
using UnityEngine;

namespace Hafaka.Items
{
    public enum ItemModelKind { Primitive, ImportedModel }
    
    public enum ItemPrimitive { Cube, Sphere, Capsule, Cylinder }

    [Serializable]
    public class ItemModelSource
    {
        [Tooltip("Primitive = a Unity shape for testing. Imported Model = a model (or mesh) from the artists.")]
        [SerializeField] private ItemModelKind kind = ItemModelKind.Primitive;
        [SerializeField] private ItemPrimitive primitive = ItemPrimitive.Cube;
        [Tooltip("The imported 3D model asset itself (FBX / OBJ / Blend), or a single Mesh.")]
        [SerializeField] private UnityEngine.Object model;
        [Tooltip("Optional. Replaces every material on the object – handy for colouring test shapes.")]
        [SerializeField] private Material materialOverride;
        [Tooltip("Length of the object's longest side, in metres.")]
        [SerializeField, Min(0.01f)] private float size = 0.25f;
        [Tooltip("Turns the model before it's fitted – e.g. X -90 for models exported lying down.")]
        [SerializeField] private Vector3 rotation;

        public ItemModelKind Kind => kind;
        public ItemPrimitive Primitive => primitive;
        public UnityEngine.Object Model => model;
        public Material MaterialOverride => materialOverride;
        public float Size => Mathf.Max(0.01f, size);
        public Vector3 Rotation => rotation;
    }
}