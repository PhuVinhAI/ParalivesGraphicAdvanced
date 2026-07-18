using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorInt : IList<int>, ICollection<int>, IEnumerable<int>, IEnumerable
{
	private FBXProperties _properties;

	public int Count => _properties.GetPropertyArrayLength();

	public bool IsReadOnly { get; }

	public int this[int index]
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

	public PropertyAccessorInt(FBXProperties properties)
	{
		_properties = properties;
		IsReadOnly = true;
	}

	public IEnumerator<int> GetEnumerator()
	{
		return new PropertyAccessorIEnumerator<int>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(int item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(int item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(int[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = GetElement(i);
		}
	}

	public bool Remove(int item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(int item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, int item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	private int GetElement(int i)
	{
		if (_properties.IsASCII)
		{
			return _properties.ASCIIGetIntValue(i);
		}
		FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
		_properties.Processor.SetActiveBinaryReader(fBXProperty);
		_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
		return _properties.BinaryConvertIntValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
	}
}
