// Editor-only price preview: reads the sale multipliers from the GameConfig in the open scene, or uses the defaults.
using System;
using Hafaka.Core;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Hafaka.EditorTools
{
    public static class EconomyPreview
    {
        private static readonly GameConfig.EconomyConfig Defaults = new();

        // NOTE: GameConfig.Economy only works in Play Mode, so this reads the scene object's saved values instead.
        public static GameConfig.EconomyConfig Get(out bool fromScene)
        {
            GameConfig config = Object.FindAnyObjectByType<GameConfig>();
            if (config)
            {
                try
                {
                    using var serialized = new SerializedObject(config);
                    if (serialized.FindProperty("economy")?.boxedValue is GameConfig.EconomyConfig economy)
                    {
                        fromScene = true;
                        return economy;
                    }
                }
                catch (InvalidOperationException)
                {
                    // NOTE: Fall through to defaults if the value can't be read for any reason.
                }
            }

            fromScene = false;
            return Defaults;
        }
    }
}