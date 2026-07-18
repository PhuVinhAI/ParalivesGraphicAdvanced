using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorLong : IList<long>, ICollection<long>, IEnumerable<long>, IEnumerable
{
	private FBXProperties _properties;

	public int Count => _properties.GetPropertyArrayLength();

	public bool IsReadOnly { get; }

	public long this[int index]
	{
		get
		{
			return GetElement(index);
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public PropertyAccessorLong(FBXProperties properties)
	{
		_properties = properties;
		IsReadOnly = true;
	}

	public IEnumerator<long> GetEnumerator()
	{
		return new PropertyAccessorIEnumerator<long>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(long item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(long item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(long[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = GetElement(i);
		}
	}

	public bool Remove(long item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(long item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, long item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	private long GetElement(int i)
	{
		if (_properties.IsASCII)
		{
			return _properties.ASCIIGetLongValue(i);
		}
		FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
		_properties.Processor.SetActiveBinaryReader(fBXProperty);
		_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
		return _properties.BinaryConvertLongValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
	}
}
