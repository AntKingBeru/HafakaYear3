// Keeps autofilled collections (ItemCatalog, CustomerBehaviourLibrary) matching the assets in their folders.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Hafaka.EditorTools
{
    public static class DataCollectionSync
    {
        [MenuItem("Hafaka/Sync Data Lists")]
        public static void SyncEverything()
        {
            foreach (var definition in DataCollectionRegistry.All)
                SyncAll(definition);
        }

        // NOTE: Syncs every collection asset of this type; creates one at the default path if none exist yet.
        public static void SyncAll(DataCollectionDefinition definition)
        {
            List<Object> assets = LoadAssetsInFolder(definition);
            foreach (var collection in FindOrCreateCollections(definition))
                Sync(collection, definition, assets);
        }

        // NOTE: Every asset of the definition's type in its folder and subfolders, sorted by file name.
        public static List<Object> LoadAssetsInFolder(DataCollectionDefinition definition)
        {
            var assets = new List<Object>();
            if (!AssetDatabase.IsValidFolder(definition.AssetFolder))
                return assets;

            assets.AddRange(AssetDatabase.FindAssets($"t:{definition.AssetType.Name}", new[] { definition.AssetFolder })
                .Select(guid => AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(guid), definition.AssetType)).Where(asset => asset != null));
            assets.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return assets;
        }

        private static List<Object> FindOrCreateCollections(DataCollectionDefinition definition)
        {
            var collections = AssetDatabase.FindAssets($"t:{definition.CollectionType.Name}")
                .Select(guid => AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(guid), definition.CollectionType))
                .Where(collection => collection).ToList();

            if (collections.Count == 0)
                collections.Add(DataAssetFactory.CreateAt(definition.CollectionType, definition.DefaultCollectionPath));
            return collections;
        }

        // NOTE: Writes only when the list actually changed, so saving it can never trigger an endless re-sync.
        private static void Sync(Object collection, DataCollectionDefinition definition, List<Object> assets)
        {
            using var serialized = new SerializedObject(collection);
            SerializedProperty list = serialized.FindProperty(definition.CollectionListProperty);
            if (list is not { isArray: true })
            {
                Debug.LogError($"[Data Tools] {collection.name} has no list called '{definition.CollectionListProperty}'.", collection);
                return;
            }
            if (Matches(list, assets))
                return;

            list.arraySize = assets.Count;
            for (var i = 0; i < assets.Count; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = assets[i];

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(collection);
            AssetDatabase.SaveAssetIfDirty(collection);
            Debug.Log($"[Data Tools] {collection.name} updated – {assets.Count} {definition.Title.ToLowerInvariant()}.", collection);
        }

        private static bool Matches(SerializedProperty list, List<Object> assets)
        {
            if (list.arraySize != assets.Count)
                return false;
            return !assets.Where((t, i) => list.GetArrayElementAtIndex(i).objectReferenceValue != t).Any();
        }
    }
}