using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorFloat : IList<float>, ICollection<float>, IEnumerable<float>, IEnumerable
{
	private FBXProperties _properties;

	public int Count => _properties.GetPropertyArrayLength();

	public bool IsReadOnly { get; }

	public float this[int index]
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

	public PropertyAccessorFloat(FBXProperties properties)
	{
		_properties = properties;
		IsReadOnly = true;
	}

	public IEnumerator<float> GetEnumerator()
	{
		return new PropertyAccessorIEnumerator<float>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(float item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(float item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(float[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = GetElement(i);
		}
	}

	public bool Remove(float item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(float item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, float item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	private float GetElement(int i)
	{
		if (_properties.IsASCII)
		{
			return _properties.ASCIIGetFloatValue(i);
		}
		FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
		_properties.Processor.SetActiveBinaryReader(fBXProperty);
		_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
		return _properties.BinaryConvertFloatValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
	}
}
