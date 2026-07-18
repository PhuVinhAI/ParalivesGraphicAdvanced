using System;
using System.Collections.Generic;

namespace TriLibCore.Ply;

public struct PlyValue
{
	private uint _intValue;

	public static PlyValue Unknown;

	public static implicit operator PlyValue(sbyte other)
	{
		return new PlyValue
		{
			_intValue = (uint)(other + 127)
		};
	}

	public static implicit operator PlyValue(byte other)
	{
		return new PlyValue
		{
			_intValue = other
		};
	}

	public static implicit operator PlyValue(ushort other)
	{
		return new PlyValue
		{
			_intValue = other
		};
	}

	public static implicit operator PlyValue(short other)
	{
		return new PlyValue
		{
			_intValue = (uint)(other + 32767)
		};
	}

	public static implicit operator PlyValue(uint other)
	{
		return new PlyValue
		{
			_intValue = other
		};
	}

	public static implicit operator PlyValue(int other)
	{
		return new PlyValue
		{
			_intValue = (uint)(other + int.MaxValue)
		};
	}

	public static implicit operator PlyValue(float other)
	{
		byte[] bytes = GetBytes(other);
		return new PlyValue
		{
			_intValue = BitConverter.ToUInt32(bytes, 0)
		};
	}

	public static implicit operator PlyValue(double other)
	{
		byte[] bytes = GetBytes((float)other);
		return new PlyValue
		{
			_intValue = BitConverter.ToUInt32(bytes, 0)
		};
	}

	public static int GetIntValue(PlyValue value, PlyProperty property)
	{
		return GetIntValue(value, property.Type);
	}

	public static int GetIntValue(PlyValue value, PlyPropertyType propertyType)
	{
		switch (propertyType)
		{
		case PlyPropertyType.UChar:
		case PlyPropertyType.UShort:
		case PlyPropertyType.UInt:
			return (int)value._intValue;
		case PlyPropertyType.Char:
			return (int)((long)value._intValue - 127L);
		case PlyPropertyType.Short:
			return (int)((long)value._intValue - 32767L);
		case PlyPropertyType.Int:
			return (int)(value._intValue - int.MaxValue);
		case PlyPropertyType.Float:
		case PlyPropertyType.Double:
			return (int)BitConverter.ToSingle(GetBytes(value._intValue), 0);
		case PlyPropertyType.List:
		case PlyPropertyType.Custom:
			return 0;
		default:
			return 0;
		}
	}

	public static float GetFloatValue(PlyValue value, PlyProperty property)
	{
		return GetFloatValue(value, property.Type);
	}

	private static float GetFloatValue(PlyValue value, PlyPropertyType propertyType)
	{
		switch (propertyType)
		{
		case PlyPropertyType.UChar:
		case PlyPropertyType.UShort:
		case PlyPropertyType.UInt:
			return value._intValue;
		case PlyPropertyType.Char:
			return (long)value._intValue - 127L;
		case PlyPropertyType.Short:
			return (long)value._intValue - 32767L;
		case PlyPropertyType.Int:
			return value._intValue - int.MaxValue;
		case PlyPropertyType.Float:
		case PlyPropertyType.Double:
			return BitConverter.ToSingle(GetBytes(value._intValue), 0);
		case PlyPropertyType.List:
		case PlyPropertyType.Custom:
			return 0f;
		default:
			return 0f;
		}
	}

	private static byte[] GetBytes(uint intValue)
	{
		return BitConverter.GetBytes(intValue);
	}

	private static byte[] GetBytes(float floatValue)
	{
		return BitConverter.GetBytes(floatValue);
	}

	public static List<PlyValue> GetListValue(int index, List<List<PlyValue>> lists)
	{
		if (index >= lists.Count)
		{
			return null;
		}
		return lists[index];
	}
}
