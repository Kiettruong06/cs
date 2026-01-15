using System;
using System.Collections.Generic;
using System.Linq;

namespace RiceStoreOOP.Core
{
    /// <summary>
    /// Generic Repository đơn giản để lưu trữ in-memory.
    /// </summary>
    public class Repository<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public void AddRange(IEnumerable<T> items) => _items.AddRange(items);

        public IReadOnlyList<T> All() => _items;

        public IEnumerable<T> Where(Func<T, bool> predicate) => _items.Where(predicate);
    }
}