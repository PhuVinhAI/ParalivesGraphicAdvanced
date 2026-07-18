using System;
using System.Collections;
using System.Collections.Generic;
using TriLibCore.Utils;
using Unity.Collections;

namespace TriLibCore.Pooling;

public class NativeArrayCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable where T : struct
{
	public NativeArray<T> Array;

	private readonly Comparer<T> _comparer;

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

	public NativeArrayCollection(int length)
	{
		_comparer = Comparer<T>.Default;
		Array = Rent(length);
		Count = length;
	}

	public NativeArrayCollection(IEnumerable<T> values, int count)
	{
		using (IEnumerator<T> enumerator = values.GetEnumerator())
		{
			Array = Rent(count);
			int num = 0;
			while (num < count && enumerator.MoveNext())
			{
				Array[num++] = enumerator.Current;
			}
			Count = count;
		}
		_comparer = Comparer<T>.Default;
	}

	private static NativeArray<T> Rent(int size)
	{
		return new NativeArray<T>(size, Allocator.Persistent);
	}

	private static void Return(NativeArray<T> array)
	{
		array.Dispose();
	}

	public void Resize(int size)
	{
		NativeArray<T> nativeArray = Rent(size);
		NativeArray<T>.Copy(Array, 0, nativeArray, 0, Count);
		Return(Array);
		Count = size;
		Array = nativeArray;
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
		for (int i = 0; i < Count; i++)
		{
			Array[i] = default(T);
		}
	}

	public bool Contains(T item)
	{
		return IndexOf(item) >= 0;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = Array[i];
		}
	}

	public bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(T item)
	{
		for (int i = 0; i < Count; i++)
		{
			if (Array[i].Equals(item))
			{
				return i;
			}
		}
		return -1;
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
		Return(Array);
	}

	public void Reverse()
	{
		for (int i = 0; i < Count / 2; i++)
		{
			T value = Array[i];
			Array[i] = Array[Count - i - 1];
			Array[Count - i - 1] = value;
		}
	}
}
