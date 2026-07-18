using System;
using System.Collections;
using System.Collections.Generic;
using TriLibCore.Utils;

namespace TriLibCore.Pooling;

public class ArrayPool<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable
{
	private readonly Comparer<T> _comparer;

	private readonly ArrayPoolBase<T> _pool;

	public T[] Array { get; private set; }

	public int Count { get; private set; }

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			return Array[index];
		}
		set
		{
			Array[index] = value;
		}
	}

	public ArrayPool(int length, ArrayPoolBase<T> pool = null)
	{
		if (pool == null)
		{
			pool = ArrayPoolBase<T>.Shared;
		}
		_pool = pool;
		_comparer = Comparer<T>.Default;
		Array = _pool.Rent(length);
		Count = length;
	}

	public ArrayPool(IEnumerable<T> values, int count, ArrayPoolBase<T> pool = null)
	{
		if (pool == null)
		{
			pool = ArrayPoolBase<T>.Shared;
		}
		_pool = pool;
		using (IEnumerator<T> enumerator = values.GetEnumerator())
		{
			Array = _pool.Rent(count);
			int num = 0;
			while (num < count && enumerator.MoveNext())
			{
				Array[num++] = enumerator.Current;
			}
			Count = count;
		}
		_comparer = Comparer<T>.Default;
	}

	public void Resize(int size)
	{
		T[] array = _pool.Rent(size);
		System.Array.Copy(Array, 0, array, 0, Count);
		_pool.Return(Array, clearArray: true);
		Count = size;
		Array = array;
	}

	public void Sort()
	{
		System.Array.Sort(Array, (T a, T b) => _comparer.Compare(a, b));
	}

	public void Sort(IComparer comparer)
	{
		System.Array.Sort(Array, comparer);
	}

	public void Sort(Comparison<T> comparison)
	{
		SortUtils.BubbleSort(this, comparison);
	}

	public IEnumerator<T> GetEnumerator()
	{
		int i = 0;
		while (i < Count)
		{
			yield return Array[i++];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		System.Array.Clear(Array, 0, Count);
	}

	public bool Contains(T item)
	{
		return IndexOf(item) >= 0;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		System.Array.Copy(Array, 0, array, arrayIndex, Count);
	}

	public bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(T item)
	{
		return System.Array.IndexOf(Array, item, 0, Count);
	}

	public void Insert(int index, T item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		_pool.Return(Array);
	}

	public void Reverse()
	{
		for (int i = 0; i < Count / 2; i++)
		{
			T val = Array[i];
			Array[i] = Array[Count - i - 1];
			Array[Count - i - 1] = val;
		}
	}
}
