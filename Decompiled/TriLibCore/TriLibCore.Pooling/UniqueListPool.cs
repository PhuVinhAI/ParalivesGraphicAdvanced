using System;
using System.Collections;
using System.Collections.Generic;
using TriLibCore.Extensions;

namespace TriLibCore.Pooling;

public class UniqueListPool<T> : IDisposable, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : struct
{
	private static class PrimeHelper
	{
		private static readonly int[] Primes = new int[72]
		{
			3, 7, 11, 17, 23, 29, 37, 47, 59, 71,
			89, 107, 131, 163, 197, 239, 293, 353, 431, 521,
			631, 761, 919, 1103, 1327, 1597, 1931, 2333, 2801, 3371,
			4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591, 17519, 21023,
			25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363,
			156437, 187751, 225307, 270371, 324449, 389357, 467237, 560689, 672827, 807403,
			968897, 1162687, 1395263, 1674319, 2009191, 2411033, 2893249, 3471899, 4166287, 4999559,
			5999471, 7199369
		};

		private static bool IsPrime(int candidate)
		{
			if ((candidate & 1) != 0)
			{
				int num = (int)Math.Sqrt(candidate);
				for (int i = 3; i <= num; i += 2)
				{
					if (candidate % i == 0)
					{
						return false;
					}
				}
				return true;
			}
			return candidate == 2;
		}

		public static int GetPrime(int min)
		{
			if (min < 0)
			{
				throw new ArgumentException("min < 0");
			}
			for (int i = 0; i < Primes.Length; i++)
			{
				int num = Primes[i];
				if (num >= min)
				{
					return num;
				}
			}
			for (int j = min | 1; j < int.MaxValue; j += 2)
			{
				if (IsPrime(j) && (j - 1) % 101 != 0)
				{
					return j;
				}
			}
			return min;
		}

		public static int ExpandPrime(int oldSize)
		{
			int num = 2 * oldSize;
			if (num > 2146435069 && 2146435069 > oldSize)
			{
				return 2146435069;
			}
			return GetPrime(num);
		}
	}

	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly UniqueListPool<T> _uniqueListPool;

		private readonly int _version;

		private int _index;

		public T Current { get; private set; }

		object IEnumerator.Current => Current;

		internal Enumerator(UniqueListPool<T> uniqueListPool)
		{
			_uniqueListPool = uniqueListPool;
			_version = uniqueListPool._version;
			Current = default(T);
			_index = 0;
		}

		public bool MoveNext()
		{
			if (_version != _uniqueListPool._version)
			{
				throw new InvalidOperationException($"Enumerator version {_version} != List version {_uniqueListPool._version}");
			}
			while (_index < _uniqueListPool._count)
			{
				if (_uniqueListPool._hashCodes[_index] >= 0)
				{
					Current = _uniqueListPool._values[_index];
					_index++;
					return true;
				}
				_index++;
			}
			_index = _uniqueListPool._count + 1;
			Current = default(T);
			return false;
		}

		void IEnumerator.Reset()
		{
			if (_version != _uniqueListPool._version)
			{
				throw new InvalidOperationException($"Enumerator version {_version} != List version {_uniqueListPool._version}");
			}
			_index = 0;
			Current = default(T);
		}

		public void Dispose()
		{
		}
	}

	private int[] _buckets;

	private int[] _hashCodes;

	private int[] _next;

	private int _count;

	private int _version;

	private int _freeList;

	private int _freeCount;

	private T[] _values;

	private readonly IEqualityComparer<T> _comparer;

	private readonly bool _throwOnResize;

	public int Count => _count - _freeCount;

	public T this[int index]
	{
		get
		{
			return _values[index];
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public ICollection<T> Keys => new LimitedEnumerator<T>(_values, Count);

	public bool IsReadOnly => false;

	public UniqueListPool(bool throwOnResize = false)
		: this(0, (IEqualityComparer<T>)null, throwOnResize)
	{
	}

	public UniqueListPool(int capacity, bool throwOnResize = false)
		: this(capacity, (IEqualityComparer<T>)null, throwOnResize)
	{
	}

	public UniqueListPool(IEqualityComparer<T> comparer, bool throwOnResize = false)
		: this(0, comparer, throwOnResize)
	{
	}

	public UniqueListPool(int capacity, IEqualityComparer<T> comparer, bool throwOnResize = false)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		Initialize(capacity);
		_comparer = comparer ?? EqualityComparer<T>.Default;
		_throwOnResize = throwOnResize;
	}

	public bool Contains(T value)
	{
		return IndexOf(value) >= 0;
	}

	public void Clear()
	{
		if (_count > 0)
		{
			for (int i = 0; i < _buckets.Length; i++)
			{
				_buckets[i] = -1;
			}
			Array.Clear(_values, 0, _values.Length);
			Array.Clear(_hashCodes, 0, _hashCodes.Length);
			Array.Clear(_next, 0, _next.Length);
			_freeList = -1;
			_count = 0;
			_freeCount = 0;
			_version++;
		}
	}

	public void Add(T value)
	{
		Insert(value, add: true);
	}

	private void Resize(int newSize, bool forceNewHashCodes)
	{
		int[] array = new int[newSize];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		T[] array2 = new T[newSize];
		int[] array3 = new int[newSize];
		int[] array4 = new int[newSize];
		Array.Copy(_values, 0, array2, 0, Count);
		Array.Copy(_hashCodes, 0, array3, 0, Count);
		Array.Copy(_next, 0, array4, 0, Count);
		if (forceNewHashCodes)
		{
			for (int j = 0; j < Count; j++)
			{
				if (array3[j] != -1)
				{
					array3[j] = _comparer.GetHashCode(array2[j]) & 0x7FFFFFFF;
				}
			}
		}
		for (int k = 0; k < Count; k++)
		{
			int num = array3[k] % newSize;
			array4[k] = array[num];
			array[num] = k;
		}
		_buckets = array;
		_values = array2;
		_hashCodes = array3;
		_next = array4;
	}

	private void Resize()
	{
		if (_throwOnResize)
		{
			throw new Exception("List resized. This is not allowed");
		}
		Resize(PrimeHelper.ExpandPrime(_count), forceNewHashCodes: false);
	}

	public bool Remove(T value)
	{
		int num = _comparer.GetHashCode(value) & 0x7FFFFFFF;
		int num2 = num % _buckets.Length;
		int num3 = -1;
		for (int num4 = _buckets[num2]; num4 >= 0; num4 = _next[num4])
		{
			if (_hashCodes[num4] == num && _comparer.Equals(_values[num4], value))
			{
				if (num3 < 0)
				{
					_buckets[num2] = _next[num4];
				}
				else
				{
					_next[num3] = _next[num4];
				}
				_hashCodes[num4] = -1;
				_next[num4] = _freeList;
				_values[num4] = default(T);
				_freeList = num4;
				_freeCount++;
				_version++;
				return true;
			}
			num3 = num4;
		}
		return false;
	}

	private void Insert(T value, bool add)
	{
		if (_buckets == null)
		{
			Initialize(0);
		}
		int num = _comparer.GetHashCode(value) & 0x7FFFFFFF;
		int num2 = num % _buckets.Length;
		int num3 = 0;
		for (int num4 = _buckets[num2]; num4 >= 0; num4 = _next[num4])
		{
			if (_hashCodes[num4] == num && _comparer.Equals(_values[num4], value))
			{
				if (add)
				{
					T val = value;
					throw new ArgumentException("Key already exists: " + val);
				}
				_version++;
				return;
			}
			num3++;
		}
		int num5;
		if (_freeCount > 0)
		{
			num5 = _freeList;
			_freeList = _next[num5];
			_freeCount--;
		}
		else
		{
			if (_count == _values.Length)
			{
				Resize();
				num2 = num % _buckets.Length;
			}
			num5 = _count;
			_count++;
		}
		_hashCodes[num5] = num;
		_next[num5] = _buckets[num2];
		_values[num5] = value;
		_buckets[num2] = num5;
		_version++;
	}

	private void Initialize(int capacity)
	{
		int prime = PrimeHelper.GetPrime(capacity);
		_buckets = new int[prime];
		for (int i = 0; i < _buckets.Length; i++)
		{
			_buckets[i] = -1;
		}
		_values = new T[prime];
		_hashCodes = new int[prime];
		_next = new int[prime];
		_freeList = -1;
	}

	public int IndexOf(T value)
	{
		if (_buckets != null)
		{
			int num = _comparer.GetHashCode(value) & 0x7FFFFFFF;
			for (int num2 = _buckets[num % _buckets.Length]; num2 >= 0; num2 = _next[num2])
			{
				if (_hashCodes[num2] == num && _comparer.Equals(_values[num2], value))
				{
					return num2;
				}
			}
		}
		return -1;
	}

	public void Insert(int index, T item)
	{
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(T[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (index < 0 || index > array.Length)
		{
			throw new ArgumentOutOfRangeException($"index = {index} array.Length = {array.Length}");
		}
		if (array.Length - index < Count)
		{
			throw new ArgumentException($"The number of elements in the list ({Count}) is greater than the available space from index to the end of the destination array {array.Length}.");
		}
		for (int i = 0; i < _count; i++)
		{
			if (_hashCodes[i] >= 0)
			{
				array[index++] = _values[i];
			}
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Dispose()
	{
		_buckets.TryToDispose();
		_values.TryToDispose();
		_hashCodes.TryToDispose();
		_next.TryToDispose();
	}
}
