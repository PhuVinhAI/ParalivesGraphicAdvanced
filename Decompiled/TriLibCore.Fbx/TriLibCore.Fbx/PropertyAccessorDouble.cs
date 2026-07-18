using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorDouble : IList<double>, ICollection<double>, IEnumerable<double>, IEnumerable
{
	private FBXProperties _properties;

	public int Count => _properties.GetPropertyArrayLength();

	public bool IsReadOnly { get; }

	public double this[int index]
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

	public PropertyAccessorDouble(FBXProperties properties)
	{
		_properties = properties;
		IsReadOnly = true;
	}

	public IEnumerator<double> GetEnumerator()
	{
		return new PropertyAccessorIEnumerator<double>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(double item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(double item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(double[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = GetElement(i);
		}
	}

	public bool Remove(double item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(double item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, double item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	private double GetElement(int i)
	{
		if (_properties.IsASCII)
		{
			return _properties.ASCIIGetDoubleValue(i);
		}
		FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
		_properties.Processor.SetActiveBinaryReader(fBXProperty);
		_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
		return _properties.BinaryConvertDoubleValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
	}
}
