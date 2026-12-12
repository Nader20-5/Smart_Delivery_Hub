using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class StorageManagement<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, TValue> _storage;
        private readonly ReadOnlyDictionary<TKey, TValue> _readOnlyItems;

        public StorageManagement()
        {
            _storage = new Dictionary<TKey, TValue>();
            _readOnlyItems = new ReadOnlyDictionary<TKey, TValue>(_storage);
        }

        public void Add(TKey key, TValue value) => _storage.Add(key, value);
        public bool Remove(TKey key) => _storage.Remove(key);

        public TValue? Search(TKey key)
        {
            return _storage.TryGetValue(key, out var value) ? value : default;
        }

        public int Count => _storage.Count;

        public IReadOnlyDictionary<TKey, TValue> GetAll() => _readOnlyItems;

    }
}