using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Services
{
    // A generic repository class that supports basic operations on any type T
    public class GenericRepository<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        // Add an item to the repository
        public void Add(T item) => _items.Add(item);

        // Retrieve a single item by condition
        public T GetById(Func<T, bool> predicate)
            => _items.FirstOrDefault(predicate);

        // Get all items as a new list
        public List<T> GetAll() => _items.ToList();

        // Remove an item by condition; returns true if removed
        public bool Remove(Func<T, bool> predicate)
        {
            var item = GetById(predicate);
            return item != null && _items.Remove(item);
        }
    }
}
