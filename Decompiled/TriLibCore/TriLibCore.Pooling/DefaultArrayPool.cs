using System;

namespace TriLibCore.Pooling;

internal sealed class DefaultArrayPool<T> : ArrayPoolBase<T>
{
	private sealed class Bucket
	{
		internal readonly int _bufferLength;

		private readonly T[][] _buffers;

		private readonly int _poolId;

		private object _lock;

		private int _index;

		internal int Id => GetHashCode();

		internal Bucket(int bufferLength, int numberOfBuffers, int poolId)
		{
			_lock = new object();
			_buffers = new T[numberOfBuffers][];
			_bufferLength = bufferLength;
			_poolId = poolId;
		}

		internal T[] Rent()
		{
			T[][] buffers = _buffers;
			T[] array = null;
			bool flag = false;
			lock (_lock)
			{
				if (_index < buffers.Length)
				{
					array = buffers[_index];
					buffers[_index++] = null;
					flag = array == null;
				}
			}
			if (flag)
			{
				array = new T[_bufferLength];
			}
			return array;
		}

		internal void Return(T[] array)
		{
			if (array.Length != _bufferLength)
			{
				throw new ArgumentException("The buffer is not associated with this pool and may not be returned to it.", "array");
			}
			lock (_lock)
			{
				if (_index != 0)
				{
					_buffers[--_index] = array;
				}
			}
		}
	}

	private const int DefaultMaxArrayLength = 1048576;

	private const int DefaultMaxNumberOfArraysPerBucket = 50;

	private static T[] s_emptyArray;

	private readonly Bucket[] _buckets;

	private int Id => GetHashCode();

	internal DefaultArrayPool()
		: this(1048576, 50)
	{
	}

	internal DefaultArrayPool(int maxArrayLength, int maxArraysPerBucket)
	{
		if (maxArrayLength <= 0)
		{
			throw new ArgumentOutOfRangeException("maxArrayLength");
		}
		if (maxArraysPerBucket <= 0)
		{
			throw new ArgumentOutOfRangeException("maxArraysPerBucket");
		}
		if (maxArrayLength > 1073741824)
		{
			maxArrayLength = 1073741824;
		}
		else if (maxArrayLength < 16)
		{
			maxArrayLength = 16;
		}
		int id = Id;
		Bucket[] array = new Bucket[Utilities.SelectBucketIndex(maxArrayLength) + 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Bucket(Utilities.GetMaxSizeForBucket(i), maxArraysPerBucket, id);
		}
		_buckets = array;
	}

	public override T[] Rent(int minimumLength)
	{
		if (minimumLength < 0)
		{
			throw new ArgumentOutOfRangeException("minimumLength");
		}
		if (minimumLength == 0)
		{
			return s_emptyArray ?? (s_emptyArray = new T[0]);
		}
		T[] array = null;
		int num = Utilities.SelectBucketIndex(minimumLength);
		if (num < _buckets.Length)
		{
			int num2 = num;
			do
			{
				array = _buckets[num2].Rent();
				if (array != null)
				{
					return array;
				}
			}
			while (++num2 < _buckets.Length && num2 != num + 2);
			return new T[_buckets[num]._bufferLength];
		}
		return new T[minimumLength];
	}

	public override void Return(T[] array, bool clearArray = false)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (array.Length == 0)
		{
			return;
		}
		int num = Utilities.SelectBucketIndex(array.Length);
		if (num < _buckets.Length)
		{
			if (clearArray)
			{
				Array.Clear(array, 0, array.Length);
			}
			_buckets[num].Return(array);
		}
	}
}
