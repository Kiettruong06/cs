using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicStoreOOP.Core
{
    /// <summary>
    /// Generic Repository đơn giản để lưu trữ in-memory.
    /// </summary>
    public class Repository<T>
    {
        private readonly List<T> _danhSach = new List<T>();

        public void Add(T phanTu) => _danhSach.Add(phanTu);

        public void AddRange(IEnumerable<T> danhSach) => _danhSach.AddRange(danhSach);

        public IReadOnlyList<T> All() => _danhSach;

        public IEnumerable<T> Where(Func<T, bool> dieuKien) => _danhSach.Where(dieuKien);
    }
}