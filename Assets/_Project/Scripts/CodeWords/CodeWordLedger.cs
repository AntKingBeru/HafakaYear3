// Issues a new code word each supplier visit and keeps all previous words (snitches may use old ones – rule 16).
using System.Linq;
using System.Collections.Generic;
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.CodeWords
{
    public class CodeWordLedger : MonoBehaviour
    {
        private const string FallbackWord = "PLACEHOLDER";

        [SerializeField] private CodeWordPool pool;

        private readonly List<string> _previousWords = new();
        private readonly List<string> _candidates = new();

        // NOTE: The word genuine banned-item buyers say this cycle. Null before the first supplier visit.
        public string CurrentWord { get; private set; }
        // NOTE: Every word used before the current one, oldest first.
        public IReadOnlyList<string> PreviousWords => _previousWords;

        public string IssueNewWord()
        {
            if (!string.IsNullOrEmpty(CurrentWord))
                _previousWords.Add(CurrentWord);
            CurrentWord = PickNewWord();

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnCodeWordIssued.Invoke(CurrentWord);
            return CurrentWord;
        }

        // NOTE: Never returns the current word, even if the pool was reused.
        public bool TryGetRandomPreviousWord(out string word)
        {
            _candidates.Clear();
            foreach (var previous in _previousWords.Where(previous => previous != CurrentWord))
                _candidates.Add(previous);

            word = _candidates.Count > 0 ? _candidates[Random.Range(0, _candidates.Count)] : null;
            return word != null;
        }

        // NOTE: Prefers never-used words; once the pool runs out, reuses any word except the one just retired.
        private string PickNewWord()
        {
            if (!pool || pool.Words.Count == 0)
            {
                Debug.LogError("[CodeWordLedger] Code word pool is missing or empty.", this);
                return FallbackWord;
            }

            string retired = _previousWords.Count > 0 ? _previousWords[^1] : null;

            _candidates.Clear();
            foreach (var word in pool.Words)
                if (!string.IsNullOrWhiteSpace(word) && !_previousWords.Contains(word)) _candidates.Add(word);

            if (_candidates.Count == 0)
                foreach (var word in pool.Words)
                    if (!string.IsNullOrWhiteSpace(word) && word != retired)
                        _candidates.Add(word);

            if (_candidates.Count == 0)
                return retired ?? FallbackWord;
            return _candidates[Random.Range(0, _candidates.Count)];
        }
    }
}