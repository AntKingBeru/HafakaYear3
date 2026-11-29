using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.CodeWords
{
    [CreateAssetMenu(menuName = "Hafaka/Code Word Pool", fileName = "CodeWordPool")]
    public class CodeWordPool : ScriptableObject
    {
        [SerializeField] private List<string> words = new();

        public IReadOnlyList<string> Words => words;
    }
}