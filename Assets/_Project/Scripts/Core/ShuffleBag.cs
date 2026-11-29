// Deals items in random order without repeats until the bag is empty, then reshuffles – exact ratios per bag.
using System;
using System.Collections.Generic;

namespace Hafaka.Core
{
    public class ShuffleBag<T>
    {
        private readonly List<T> _contents; 
        private readonly List<T> _remaining = new();
        
        public ShuffleBag(IEnumerable<T> contents)
        {
            _contents = new List<T>(contents ?? throw new ArgumentNullException(nameof(contents)));
            if (_contents.Count == 0)
                throw new ArgumentException("ShuffleBag needs at least one item.", nameof(contents));
        }
        
        // NOTE: Refills and reshuffles automatically when empty.
        public T Next()
        {
            if (_remaining.Count == 0)
                Refill();
            int last = _remaining.Count - 1;
            T item = _remaining[last];
            _remaining.RemoveAt(last);
            return item;
        }
        
        private void Refill()
        {
            _remaining.AddRange(_contents);
            for (var i = _remaining.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (_remaining[i], _remaining[j]) = (_remaining[j], _remaining[i]);
            }
        }
    }
}