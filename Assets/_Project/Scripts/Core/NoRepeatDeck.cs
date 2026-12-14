using System.Collections.Generic;
using UnityEngine;

namespace Hafaka.Core
{
    public class NoRepeatDeck<T> where T : class
    {
        private readonly List<T> _items = new();
        private readonly List<T> _remaining = new();
        private T _last;

        public NoRepeatDeck(IEnumerable<T> items)
        {
            if (Equals(items, _items))
                return;
            foreach (var item in items)
                if (item != null && !_items.Contains(item))
                    _items.Add(item);
        }
        
        public int Count => _items.Count;

        public T Draw()
        {
            if (_items.Count == 0)
                return null;
            if (_remaining.Count == 0)
                Refill();
            
            int top = _remaining.Count - 1;
            _last = _remaining[top];
            _remaining.RemoveAt(top);
            return _last;
        }

        private void Refill()
        {
            _remaining.AddRange(_items);
            for (var i = _remaining.Count - 1; i >= 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (_remaining[i], _remaining[j]) = (_remaining[j], _remaining[i]);
            }
            
            int top = _remaining.Count - 1;
            if (top > 0 && _remaining[top] == _last)
                (_remaining[0], _remaining[top]) = (_remaining[top], _remaining[0]);
        }
    }
}