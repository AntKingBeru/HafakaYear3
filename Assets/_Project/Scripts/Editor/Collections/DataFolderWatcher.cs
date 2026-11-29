// Watches the data folders: when assets are created, deleted or moved there, the matching collection re-syncs itself.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;

namespace Hafaka.EditorTools
{
    public class DataFolderWatcher : AssetPostprocessor
    {
        private static readonly HashSet<DataCollectionDefinition> PendingSyncs = new();

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (var definition in DataCollectionRegistry.All)
            {
                string folder = definition.AssetFolder + "/";
                // NOTE: movedFrom catches assets dragged OUT of the folder, so they leave the list too.
                if (AnyUnder(folder, imported) || AnyUnder(folder, deleted) || AnyUnder(folder, moved) || AnyUnder(folder, movedFrom))
                    QueueSync(definition);
            }
        }

        // NOTE: Deferred until the import is done and batched, so changing many files at once causes one sync.
        private static void QueueSync(DataCollectionDefinition definition)
        {
            if (PendingSyncs.Count == 0)
                EditorApplication.delayCall += FlushSyncs;
            PendingSyncs.Add(definition);
        }

        private static void FlushSyncs()
        {
            var toSync = new List<DataCollectionDefinition>(PendingSyncs);
            PendingSyncs.Clear();
            foreach (var definition in toSync)
                DataCollectionSync.SyncAll(definition);
        }

        private static bool AnyUnder(string folder, string[] paths) => paths.Any(path => path.StartsWith(folder, System.StringComparison.Ordinal));
    }
}