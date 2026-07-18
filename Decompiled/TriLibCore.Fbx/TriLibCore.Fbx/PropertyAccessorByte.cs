using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorByte : IList<byte>, ICollection<byte>, IEnumerable<byte>, IEnumerable
{
	private FBXProperties _properties;

	public int Count => _properties.GetPropertyArrayLength();

	public bool IsReadOnly { get; }

	public byte this[int index]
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

	public PropertyAccessorByte(FBXProperties properties)
	{
		_properties = properties;
		IsReadOnly = true;
	}

	public IEnumerator<byte> GetEnumerator()
	{
		return new PropertyAccessorIEnumerator<byte>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(byte item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(byte item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(byte[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = GetElement(i);
		}
	}

	public bool Remove(byte item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(byte item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, byte item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	private byte GetElement(int i)
	{
		if (_properties.IsASCII)
		{
			return _properties.ASCIIGetByteValue(i);
		}
		FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
		_properties.Processor.SetActiveBinaryReader(fBXProperty);
		_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
		return _properties.BinaryConvertByteValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
	}
}
