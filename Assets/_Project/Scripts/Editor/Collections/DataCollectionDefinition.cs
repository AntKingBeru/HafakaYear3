// Describes one autofilled data collection: which asset type lives in which folder, and which list asset collects them.
using System;

namespace Hafaka.EditorTools
{
    public sealed class DataCollectionDefinition
    {
        // NOTE: Items and behaviors both store their shown name in this serialized field.
        public const string NameProperty = "displayName";

        public DataCollectionDefinition(string title, string singularName, Type assetType, string assetFolder,
            string assetNamePrefix, Type collectionType, string collectionListProperty,
            string defaultCollectionPath)
        {
            Title = title;
            SingularName = singularName;
            AssetType = assetType;
            AssetFolder = assetFolder;
            AssetNamePrefix = assetNamePrefix;
            CollectionType = collectionType;
            CollectionListProperty = collectionListProperty;
            DefaultCollectionPath = defaultCollectionPath;
        }

        public string Title { get; } // NOTE: Plural, shown in the tools ("Items").
        public string SingularName { get; } // NOTE: Used in messages ("item").
        public Type AssetType { get; }
        public string AssetFolder { get; } // NOTE: Every AssetType asset in here (and subfolders) is collected.
        public string AssetNamePrefix { get; } // NOTE: New files are named <prefix><Name>.asset.
        public Type CollectionType { get; }
        public string CollectionListProperty { get; } // NOTE: Serialized list field on the collection asset.
        public string DefaultCollectionPath { get; } // NOTE: Where the collection is created if none exists.
    }
}