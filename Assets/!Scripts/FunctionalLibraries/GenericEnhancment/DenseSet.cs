using System.Collections.Generic;
using System.Collections;

namespace GenericExtensions
{
	public class DenseSet<T> : IReadOnlyList<T>	
	{
		private readonly List<T> values = new();
		private readonly Dictionary<T, int> registry = new();

		public int Count => values.Count;

		public T this[int index] => values[index];

		public void Add(T item)
		{
			registry.Add(item, Count);
			values.Add(item);
		}

		public void Remove(T item)
		{
			var itemIndex = registry[item];
			values[itemIndex] = values[Count - 1];
			registry[values[itemIndex]] = itemIndex;

			values.RemoveAt(Count - 1);
			registry.Remove(item);
		}

		public void Clear()
		{
			values.Clear();
			registry.Clear();
		}

		public bool Contains(T item) => registry.ContainsKey(item);
		
		public List<T>.Enumerator GetEnumerator() => values.GetEnumerator();

		IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}
}