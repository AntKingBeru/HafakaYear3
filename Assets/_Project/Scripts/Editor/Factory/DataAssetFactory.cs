// Creates, duplicates, renames and safely deletes data assets – folders are created and file names cleaned up as needed.
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Hafaka.EditorTools
{
    public static class DataAssetFactory
    {
        // NOTE: Creates "<prefix><Name>.asset" in the definition's folder with its shown name already filled in.
        public static Object CreateInFolder(DataCollectionDefinition definition, string shownName)
        {
            // NOTE: Folder FIRST – GenerateUniqueAssetPath returns "" when the folder doesn't exist yet (first asset of a new kind).
            EnsureFolder(definition.AssetFolder);
            string path = AssetDatabase.GenerateUniqueAssetPath(
                $"{definition.AssetFolder}/{definition.AssetNamePrefix}{ToFileName(shownName)}.asset");
            Object asset = CreateAt(definition.AssetType, path);

            using var serialized = new SerializedObject(asset);
            SerializedProperty nameProperty = serialized.FindProperty(DataCollectionDefinition.NameProperty);
            if (nameProperty != null)
            {
                nameProperty.stringValue = shownName.Trim();
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssetIfDirty(asset);
            }
            return asset;
        }

        // NOTE: Creates an empty asset of the given ScriptableObject type at an exact path, making any missing folders.
        public static Object CreateAt(Type type, string path)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException($"[Data Tools] No path given for the new {type.Name} asset.", nameof(path));

            EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            ScriptableObject asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static Object Duplicate(Object asset)
        {
            string path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path))
                return null;
            string copyPath = AssetDatabase.GenerateUniqueAssetPath(path);
            return AssetDatabase.CopyAsset(path, copyPath) ? AssetDatabase.LoadMainAssetAtPath(copyPath) : null;
        }

        // NOTE: Asks first, then moves the file to the computer's trash (recoverable) – never a hard delete.
        public static bool ConfirmAndTrash(Object asset)
        {
            string path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path))
                return false;

            bool confirmed = EditorUtility.DisplayDialog("Delete?",
                $"Move \"{asset.name}\" to the trash?\nYou can restore it from your computer's trash.", "Delete", "Cancel");
            return confirmed && AssetDatabase.MoveAssetToTrash(path);
        }

        public static void RenameToMatch(Object asset, string prefix, string shownName)
        {
            if (string.IsNullOrWhiteSpace(shownName))
            {
                EditorUtility.DisplayDialog("Can't rename", "Give it a name first.", "OK");
                return;
            }

            string newName = prefix + ToFileName(shownName);
            if (asset.name == newName)
                return;

            string error = AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(asset), newName);
            if (!string.IsNullOrEmpty(error))
                EditorUtility.DisplayDialog("Can't rename", error, "OK");
        }

        // NOTE: "blue pills!" -> "BluePills": no spaces, no characters that are illegal in file names.
        public static string ToFileName(string shownName)
        {
            if (string.IsNullOrWhiteSpace(shownName))
                return "New";

            char[] invalid = Path.GetInvalidFileNameChars();
            var builder = new StringBuilder();
            bool capitalizeNext = true;

            foreach (char c in shownName.Trim())
            {
                if (char.IsWhiteSpace(c))
                {
                    capitalizeNext = true;
                    continue;
                }
                
                if (Array.IndexOf(invalid, c) >= 0)
                    continue;
                builder.Append(capitalizeNext ? char.ToUpperInvariant(c) : c);
                capitalizeNext = false;
            }
            return builder.Length > 0 ? builder.ToString() : "New";
        }

        // NOTE: Creates every missing folder along an "Assets/..." path.
        public static void EnsureFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder))
                return;
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}