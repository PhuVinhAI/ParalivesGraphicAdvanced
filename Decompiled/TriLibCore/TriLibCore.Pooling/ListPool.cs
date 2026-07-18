using System;
using System.Collections;
using System.Collections.Generic;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Pooling;

public class ListPool<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable where T : struct
{
	private readonly Comparer<T> _comparer;

	public T[] Array;

	private int _capacity;

	private readonly ArrayPoolBase<T> _pool;

	private readonly bool _throwOnResize;

	public int Count { get; private set; }

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			if (index < 0 || index >= Array.Length)
			{
				return default(T);
			}
			return Array[index];
		}
		set
		{
			if (index >= _capacity)
			{
				Resize(index + 1);
			}
			Array[index] = value;
			Count = Mathf.Max(Count, index + 1);
		}
	}

	public ListPool(int capacity, ArrayPoolBase<T> pool = null, bool throwOnResize = false)
	{
		if (pool == null)
		{
			pool = ArrayPoolBase<T>.Shared;
		}
		_pool = pool;
		Array = _pool.Rent(capacity);
		_capacity = Array.Length;
		_comparer = Comparer<T>.Default;
		_throwOnResize = throwOnResize;
	}

	public ListPool(IEnumerable<T> values, int count, ArrayPoolBase<T> pool = null, bool throwOnResize = false)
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
			_capacity = Array.Length;
		}
		_comparer = Comparer<T>.Default;
		_throwOnResize = throwOnResize;
	}

	public void Sort()
	{
		System.Array.Sort(Array, (T a, T b) => _comparer.Compare(a, b));
	}

	public void Sort(IComparer comparer)
	{
		System.Array.Sort(Array, 0, Count, comparer);
	}

	public void Sort(Comparison<T> comparison)
	{
		SortUtils.BubbleSort(this, comparison);
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return Array[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		if (Count >= _capacity)
		{
			Resize(Count);
		}
		Array[Count++] = item;
	}

	public void Resize(int size)
	{
		if (_throwOnResize)
		{
			throw new Exception("List resized. This is not allowed.");
		}
		T[] array = _pool.Rent(size * 2);
		System.Array.Copy(Array, 0, array, 0, Count);
		_pool.Return(Array, clearArray: true);
		_capacity = array.Length;
		Array = array;
	}

	public void Clear()
	{
		System.Array.Clear(Array, 0, Count);
		Count = 0;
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
		int num = IndexOf(item);
		if (num >= 0)
		{
			RemoveAt(num);
			return true;
		}
		return false;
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
		for (int i = index; i < Array.Length - 1; i++)
		{
			Array[i] = Array[i + 1];
		}
	}

	public void Dispose()
	{
		_pool.Return(Array, clearArray: true);
		Count = 0;
		_capacity = 0;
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
