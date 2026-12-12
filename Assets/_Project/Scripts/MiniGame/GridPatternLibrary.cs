using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.MiniGame
{
    [CreateAssetMenu(menuName = "Hafaka/Mini-Game/Grid Pattern Library", fileName = "GridPatternLibrary")]
    public class GridPatternLibrary : ScriptableObject
    {
        [SerializeField] private List<GridPattern> patterns = new();
        
        public IReadOnlyList<GridPattern> Patterns => patterns;
    }
}