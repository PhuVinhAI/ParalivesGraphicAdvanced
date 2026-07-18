using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace TriLibCore.Fbx;

public class PropertyAccessorIEE754 : IList<float>, ICollection<float>, IEnumerable<float>, IEnumerable
{
	private FBXProperties _properties;

	private readonly byte[] _bytesInt;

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

	private unsafe byte[] GetBytesInt(int value, int offset)
	{
		byte[] bytesInt = _bytesInt;
		fixed (byte* ptr = &bytesInt[offset])
		{
			*(int*)ptr = value;
		}
		return bytesInt;
	}

	public PropertyAccessorIEE754(FBXProperties properties)
	{
		_properties = properties;
		_bytesInt = new byte[4];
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
		int value;
		if (_properties.IsASCII)
		{
			value = _properties.ASCIIGetIntValue(i);
		}
		else
		{
			FBXProperty fBXProperty = _properties.Processor.LoadArrayProperty(_properties.BasePropertyIndex);
			_properties.Processor.SetActiveBinaryReader(fBXProperty);
			_properties.Processor.ActiveBinaryReader.BaseStream.Seek(fBXProperty.Position + i * _properties.Processor.ActiveSubDataSize, SeekOrigin.Begin);
			value = _properties.BinaryConvertIntValue(_properties.Processor.ActiveBinaryReader, fBXProperty);
		}
		float num = BitConverter.ToSingle(GetBytesInt(value, 0), 0);
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		return num;
	}
}
