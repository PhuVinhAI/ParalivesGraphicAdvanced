using System;
using System.Globalization;
using System.IO;
using System.Text;
using TriLibCore.Fbx.Reader;
using UnityEngine;

namespace TriLibCore.Fbx;

public struct FBXProperties
{
	public int BasePropertyIndex;

	public int ArrayLength;

	public int PropertiesCount { get; }

	public FBXProcessor Processor { get; }

	public bool IsASCII => Processor.FBXBinaryReader == null;

	public FBXProperties(FBXProcessor processor, int propertiesCount)
	{
		Processor = processor;
		ArrayLength = 0;
		BasePropertyIndex = Processor.PropertiesCount;
		PropertiesCount = propertiesCount;
	}

	public FBXProperties(FBXProcessor processor, int propertiesCount, int basePropertyIndex, int arrayLength)
	{
		Processor = processor;
		ArrayLength = arrayLength;
		BasePropertyIndex = basePropertyIndex;
		PropertiesCount = propertiesCount;
	}

	public string DumpValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty fBXProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(fBXProperty.Position, SeekOrigin.Begin);
		return fBXProperty.PropertyType switch
		{
			'C' => GetByteValue(index).ToString(), 
			'Y' => GetShortValue(index).ToString(), 
			'B' => GetBoolValue(index).ToString(), 
			'I' => GetIntValue(index).ToString(), 
			'L' => GetLongValue(index).ToString(), 
			'F' => GetFloatValue(index).ToString(CultureInfo.InvariantCulture), 
			'D' => GetDoubleValue(index).ToString(CultureInfo.InvariantCulture), 
			'S' => "\"" + GetStringValue(index) + "\"", 
			'c' => "a:", 
			'y' => "a:", 
			'b' => "a:", 
			'i' => "a:", 
			'l' => "a:", 
			'f' => "a:", 
			'd' => "a:", 
			_ => null, 
		};
	}

	public string GetStringValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetStringValue(index);
		}
		return ASCIIGetStringValue(index);
	}

	public byte GetByteValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetByteValue(index);
		}
		return ASCIIGetByteValue(index);
	}

	public short GetShortValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetShortValue(index);
		}
		return ASCIIGetShortValue(index);
	}

	public int GetIntValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetIntValue(index);
		}
		return ASCIIGetIntValue(index);
	}

	public long GetLongValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetLongValue(index);
		}
		return ASCIIGetLongValue(index);
	}

	public float GetFloatValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetFloatValue(index);
		}
		return ASCIIGetFloatValue(index);
	}

	public double GetDoubleValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetDoubleValue(index);
		}
		return ASCIIGetDoubleValue(index);
	}

	public bool GetBoolValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetBoolValue(index);
		}
		return ASCIIGetBoolValue(index);
	}

	public Vector2 GetVector2Value(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetVector2Value(index);
		}
		return ASCIIGetVector2Value(index);
	}

	public Vector3 GetVector3Value(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetVector3Value(index);
		}
		return ASCIIGetVector3Value(index);
	}

	public Vector4 GetVector4Value(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetVector4Value(index);
		}
		return ASCIIGetVector4Value(index);
	}

	public Color GetColorValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetColorValue(index);
		}
		return ASCIIGetColorValue(index);
	}

	public Color GetColorAlphaValue(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetColorAlphaValue(index);
		}
		return ASCIIGetColorAlphaValue(index);
	}

	public Matrix4x4 GetMatrixValue()
	{
		if (!IsASCII)
		{
			return BinaryGetMatrixValue();
		}
		return ASCIIGetMatrixValue();
	}

	public int GetPropertyArrayLength()
	{
		if (!IsASCII)
		{
			return BinaryGetPropertyArrayLength();
		}
		return ASCIIGetPropertyArrayLength();
	}

	private string BinaryGetStringValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty fBXProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		int arrayLength = fBXProperty.ArrayLength;
		if (arrayLength <= 0)
		{
			return null;
		}
		binaryReader.BaseStream.Seek(fBXProperty.Position, SeekOrigin.Begin);
		if (arrayLength >= Processor.FBXBinaryReader.Buffer.Length)
		{
			throw new Exception("Invalid string");
		}
		Array.Clear(Processor.FBXBinaryReader.Buffer, 0, Processor.FBXBinaryReader.Buffer.Length);
		Array.Clear(Processor.FBXBinaryReader.Chars, 0, Processor.FBXBinaryReader.Chars.Length);
		binaryReader.BaseStream.Read(Processor.FBXBinaryReader.Buffer, 0, arrayLength);
		long hash = FBXProcessor.GetHash(Processor.FBXBinaryReader.Buffer, arrayLength);
		if (!Processor.Strings.TryGetValue(hash, out var value))
		{
			Encoding.UTF8.GetChars(Processor.FBXBinaryReader.Buffer, 0, arrayLength, Processor.FBXBinaryReader.Chars, 0);
			int num = 0;
			int num2 = 0;
			do
			{
				num2 = ((Processor.FBXBinaryReader.Chars[num++] == '\0') ? (num2 + 1) : 0);
			}
			while (num < Processor.FBXBinaryReader.Buffer.Length && num2 < 2);
			value = new string(Processor.FBXBinaryReader.Chars, 0, num - 2);
			Processor.Strings.Add(hash, value);
		}
		return value;
	}

	private byte BinaryGetByteValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertByteValue(binaryReader, binaryProperty);
	}

	public byte BinaryConvertByteValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return (byte)binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return (byte)binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return (byte)binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return (byte)binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return (byte)binaryReader.ReadSingle();
		case 'D':
		case 'd':
			return (byte)binaryReader.ReadDouble();
		default:
			return 0;
		}
	}

	private short BinaryGetShortValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertShortValue(binaryReader, binaryProperty);
	}

	public short BinaryConvertShortValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return (short)binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return (short)binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return (short)binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return (short)binaryReader.ReadSingle();
		case 'D':
		case 'd':
			return (short)binaryReader.ReadDouble();
		default:
			return 0;
		}
	}

	private int BinaryGetIntValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertIntValue(binaryReader, binaryProperty);
	}

	public int BinaryConvertIntValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return (int)binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return (int)binaryReader.ReadSingle();
		case 'D':
		case 'd':
			return (int)binaryReader.ReadDouble();
		default:
			return 0;
		}
	}

	private long BinaryGetLongValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertLongValue(binaryReader, binaryProperty);
	}

	public long BinaryConvertLongValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return (long)binaryReader.ReadSingle();
		case 'D':
		case 'd':
			return (long)binaryReader.ReadDouble();
		default:
			return 0L;
		}
	}

	private float BinaryGetFloatValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertFloatValue(binaryReader, binaryProperty);
	}

	public float BinaryConvertFloatValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return (int)binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return binaryReader.ReadSingle();
		case 'D':
		case 'd':
		{
			double num = binaryReader.ReadDouble();
			return (float)(FbxReader.FBXConversionPrecision.HasValue ? (FbxReader.FBXConversionPrecision.Value * num) : num);
		}
		default:
			return 0f;
		}
	}

	private double BinaryGetDoubleValue(int index)
	{
		BinaryReader binaryReader;
		FBXProperty binaryProperty = Processor.LoadProperty(BasePropertyIndex, index, out binaryReader);
		binaryReader.BaseStream.Seek(binaryProperty.Position, SeekOrigin.Begin);
		return BinaryConvertDoubleValue(binaryReader, binaryProperty);
	}

	public double BinaryConvertDoubleValue(BinaryReader binaryReader, FBXProperty binaryProperty)
	{
		switch (binaryProperty.PropertyType)
		{
		case 'C':
		case 'R':
		case 'c':
			return (int)binaryReader.ReadByte();
		case 'Y':
		case 'y':
			return binaryReader.ReadInt16();
		case 'B':
		case 'b':
			return binaryReader.ReadInt32();
		case 'I':
		case 'i':
			return binaryReader.ReadInt32();
		case 'L':
		case 'l':
			return binaryReader.ReadInt64();
		case 'F':
		case 'f':
			return binaryReader.ReadSingle();
		case 'D':
		case 'd':
			return binaryReader.ReadDouble();
		default:
			return 0.0;
		}
	}

	public PropertyAccessorByte GetByteValues()
	{
		return new PropertyAccessorByte(this);
	}

	private PropertyAccessorShort GetShortValues()
	{
		return new PropertyAccessorShort(this);
	}

	public PropertyAccessorIEE754 GetIEE754Values()
	{
		return new PropertyAccessorIEE754(this);
	}

	public PropertyAccessorInt GetIntValues()
	{
		return new PropertyAccessorInt(this);
	}

	public PropertyAccessorLong GetLongValues()
	{
		return new PropertyAccessorLong(this);
	}

	public PropertyAccessorFloat GetFloatValues()
	{
		return new PropertyAccessorFloat(this);
	}

	private PropertyAccessorDouble GetDoubleValues()
	{
		return new PropertyAccessorDouble(this);
	}

	private bool BinaryGetBoolValue(int index)
	{
		return BinaryGetIntValue(index) == 1;
	}

	private Vector2 BinaryGetVector2Value(int index)
	{
		float x = BinaryGetFloatValue(index);
		float y = BinaryGetFloatValue(index + 1);
		return new Vector2(x, y);
	}

	private Vector3 BinaryGetVector3Value(int index)
	{
		float x = BinaryGetFloatValue(index);
		float y = BinaryGetFloatValue(index + 1);
		float z = BinaryGetFloatValue(index + 2);
		return new Vector3(x, y, z);
	}

	private Vector4 BinaryGetVector4Value(int index)
	{
		float x = BinaryGetFloatValue(index);
		float y = BinaryGetFloatValue(index + 1);
		float z = BinaryGetFloatValue(index + 2);
		float w = BinaryGetFloatValue(index + 3);
		return new Vector4(x, y, z, w);
	}

	private Color BinaryGetColorValue(int index)
	{
		float r = BinaryGetFloatValue(index);
		float g = BinaryGetFloatValue(index + 1);
		float b = BinaryGetFloatValue(index + 2);
		return new Color(r, g, b, 1f);
	}

	private Color BinaryGetColorAlphaValue(int index)
	{
		float r = BinaryGetFloatValue(index);
		float g = BinaryGetFloatValue(index + 1);
		float b = BinaryGetFloatValue(index + 2);
		float a = BinaryGetFloatValue(index + 3);
		return new Color(r, g, b, a);
	}

	private Matrix4x4 BinaryGetMatrixValue()
	{
		Matrix4x4 identity = Matrix4x4.identity;
		PropertyAccessorFloat floatValues = GetFloatValues();
		for (int i = 0; i < floatValues.Count; i++)
		{
			identity[i] = floatValues[i];
			if (i >= 16)
			{
				break;
			}
		}
		return identity;
	}

	private int BinaryGetPropertyArrayLength()
	{
		return Processor.GetProperty(BasePropertyIndex, 0).ArrayLength;
	}

	private FBXProperty BinaryGetProperty(int index)
	{
		return Processor.GetProperty(BasePropertyIndex, index);
	}

	private string ASCIIGetProperty(int index)
	{
		return Processor.GetProperty(BasePropertyIndex, index).StringValue;
	}

	private string ASCIIGetStringValue(int index)
	{
		return ASCIIGetProperty(index);
	}

	public byte ASCIIGetByteValue(int index)
	{
		byte.TryParse(ASCIIGetProperty(index), out var result);
		return result;
	}

	public short ASCIIGetShortValue(int index)
	{
		short.TryParse(ASCIIGetProperty(index), out var result);
		return result;
	}

	public int ASCIIGetIntValue(int index)
	{
		int.TryParse(ASCIIGetProperty(index), out var result);
		return result;
	}

	public long ASCIIGetLongValue(int index)
	{
		long.TryParse(ASCIIGetProperty(index), out var result);
		return result;
	}

	public float ASCIIGetFloatValue(int index)
	{
		float.TryParse(ASCIIGetProperty(index), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	public double ASCIIGetDoubleValue(int index)
	{
		double.TryParse(ASCIIGetProperty(index), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private bool ASCIIGetBoolValue(int index)
	{
		int.TryParse(ASCIIGetProperty(index), out var result);
		return result != 0;
	}

	private Vector2 ASCIIGetVector2Value(int index)
	{
		float x = ASCIIGetFloatValue(index);
		float y = ASCIIGetFloatValue(index + 1);
		return new Vector2(x, y);
	}

	private Vector3 ASCIIGetVector3Value(int index)
	{
		float x = ASCIIGetFloatValue(index);
		float y = ASCIIGetFloatValue(index + 1);
		float z = ASCIIGetFloatValue(index + 2);
		return new Vector3(x, y, z);
	}

	private Vector4 ASCIIGetVector4Value(int index)
	{
		float x = ASCIIGetFloatValue(index);
		float y = ASCIIGetFloatValue(index + 1);
		float z = ASCIIGetFloatValue(index + 2);
		float w = ASCIIGetFloatValue(index + 3);
		return new Vector4(x, y, z, w);
	}

	private Color ASCIIGetColorValue(int index)
	{
		float r = ASCIIGetFloatValue(index);
		float g = ASCIIGetFloatValue(index + 1);
		float b = ASCIIGetFloatValue(index + 2);
		return new Color(r, g, b, 1f);
	}

	private Color ASCIIGetColorAlphaValue(int index)
	{
		float r = ASCIIGetFloatValue(index);
		float g = ASCIIGetFloatValue(index + 1);
		float b = ASCIIGetFloatValue(index + 2);
		float a = ASCIIGetFloatValue(index + 3);
		return new Color(r, g, b, a);
	}

	private Matrix4x4 ASCIIGetMatrixValue()
	{
		Matrix4x4 result = default(Matrix4x4);
		for (int i = 0; i < 16; i++)
		{
			result[i] = ASCIIGetFloatValue(i);
		}
		return result;
	}

	private int ASCIIGetPropertyArrayLength()
	{
		return ArrayLength;
	}

	public char GetPropertyType(int index)
	{
		if (!IsASCII)
		{
			return BinaryGetProperty(index).PropertyType;
		}
		return 'S';
	}

	public void ReleaseProperty(int index)
	{
		if (!IsASCII)
		{
			Processor.ReleaseBinaryProperty(BasePropertyIndex, index);
		}
	}
}
