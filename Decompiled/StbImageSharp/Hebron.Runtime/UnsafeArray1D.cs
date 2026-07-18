using System;
using System.Runtime.InteropServices;

namespace Hebron.Runtime;

public class UnsafeArray1D<T> where T : struct
{
	private readonly T[] _data;

	private readonly GCHandle _pinHandle;

	internal GCHandle PinHandle => _pinHandle;

	public T this[int index]
	{
		get
		{
			return _data[index];
		}
		set
		{
			_data[index] = value;
		}
	}

	public UnsafeArray1D(int size)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		_data = new T[size];
		_pinHandle = GCHandle.Alloc(_data, GCHandleType.Pinned);
	}

	public UnsafeArray1D(T[] data, int sizeOf)
	{
		if (sizeOf <= 0)
		{
			throw new ArgumentOutOfRangeException("sizeOf");
		}
		_data = data ?? throw new ArgumentNullException("data");
		_pinHandle = GCHandle.Alloc(_data, GCHandleType.Pinned);
	}

	~UnsafeArray1D()
	{
		_pinHandle.Free();
	}

	public unsafe void* ToPointer()
	{
		return _pinHandle.AddrOfPinnedObject().ToPointer();
	}

	public unsafe static implicit operator void*(UnsafeArray1D<T> array)
	{
		return array.ToPointer();
	}

	public unsafe static void* operator +(UnsafeArray1D<T> array, int delta)
	{
		return array.ToPointer();
	}
}
