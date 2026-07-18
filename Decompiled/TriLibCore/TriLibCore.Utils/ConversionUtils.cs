using System;
using System.Collections.Generic;
using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Utils;

public static class ConversionUtils
{
	private static readonly Func<Vector2, Vector2> vector2ByPass = Vector2Bypass;

	private static readonly Func<Vector3, Vector3> vector3ByPass = Vector3Bypass;

	private static readonly Func<Vector4, Vector4> vector4ByPass = Vector4Bypass;

	private static readonly Func<Vector4Int, Vector4Int> vector4IntByPass = Vector4IntBypass;

	private static readonly Func<Quaternion, Quaternion> quaternionBypass = QuaternionBypass;

	private static readonly Func<Color, Color> colorBypass = ColorBypass;

	private static readonly Func<Matrix4x4, Matrix4x4> matrixByPass = MatrixByPass;

	private static readonly Func<float, float> floatBypass = FloatBypass;

	private static readonly Func<int, int> intBypass = IntBypass;

	private static readonly Func<byte, byte> byteBypass = ByteBypass;

	private static readonly Func<float, int> floatToInt = FloatToInt;

	private static readonly Func<int, float> intToFloat = IntToFloat;

	private static readonly Func<byte, int> byteToInt = ByteToInt;

	private static readonly Func<int, byte> intToByte = IntToByte;

	private static readonly Func<Vector3, Color> vector3ToColor = Vector3ToColor;

	private static readonly Func<Color, Vector3> colorToVector3 = ColorToVector3;

	private static readonly Func<Vector4, Color> vector4ToColor = Vector4ToColor;

	private static readonly Func<Color, Vector4> colorToVector4 = ColorToVector4;

	private static readonly Func<Vector4, Quaternion> vector4ToQuaternion = Vector4ToQuaternion;

	private static readonly Func<Quaternion, Vector4> quaternionToVector4 = QuaternionToVector4;

	private static readonly Func<Vector4, Vector4Int> vector4ToVector4Int = Vector4ToVector4Int;

	private static readonly Func<Vector4Int, Vector4> vector4IntToVector4 = Vector4IntToVector4;

	private static readonly Dictionary<TypeKey, object> Converters = new Dictionary<TypeKey, object>
	{
		{
			new TypeKey(typeof(Vector2), typeof(Vector2)),
			vector2ByPass
		},
		{
			new TypeKey(typeof(Vector3), typeof(Vector3)),
			vector3ByPass
		},
		{
			new TypeKey(typeof(Vector4), typeof(Vector4)),
			vector4ByPass
		},
		{
			new TypeKey(typeof(Vector4Int), typeof(Vector4Int)),
			vector4IntByPass
		},
		{
			new TypeKey(typeof(Quaternion), typeof(Quaternion)),
			quaternionBypass
		},
		{
			new TypeKey(typeof(Color), typeof(Color)),
			colorBypass
		},
		{
			new TypeKey(typeof(Matrix4x4), typeof(Matrix4x4)),
			matrixByPass
		},
		{
			new TypeKey(typeof(float), typeof(float)),
			floatBypass
		},
		{
			new TypeKey(typeof(int), typeof(int)),
			intBypass
		},
		{
			new TypeKey(typeof(byte), typeof(byte)),
			byteBypass
		},
		{
			new TypeKey(typeof(float), typeof(int)),
			floatToInt
		},
		{
			new TypeKey(typeof(int), typeof(float)),
			intToFloat
		},
		{
			new TypeKey(typeof(byte), typeof(int)),
			byteToInt
		},
		{
			new TypeKey(typeof(int), typeof(byte)),
			intToByte
		},
		{
			new TypeKey(typeof(Vector3), typeof(Color)),
			vector3ToColor
		},
		{
			new TypeKey(typeof(Color), typeof(Vector3)),
			colorToVector3
		},
		{
			new TypeKey(typeof(Vector4), typeof(Color)),
			vector4ToColor
		},
		{
			new TypeKey(typeof(Color), typeof(Vector4)),
			colorToVector4
		},
		{
			new TypeKey(typeof(Vector4), typeof(Quaternion)),
			vector4ToQuaternion
		},
		{
			new TypeKey(typeof(Quaternion), typeof(Vector4)),
			quaternionToVector4
		},
		{
			new TypeKey(typeof(Vector4), typeof(Vector4Int)),
			vector4ToVector4Int
		},
		{
			new TypeKey(typeof(Vector4Int), typeof(Vector4)),
			vector4IntToVector4
		}
	};

	private static Vector2 Vector2Bypass(Vector2 other)
	{
		return other;
	}

	private static Vector3 Vector3Bypass(Vector3 other)
	{
		return other;
	}

	private static Vector4 Vector4Bypass(Vector4 other)
	{
		return other;
	}

	private static Vector4Int Vector4IntBypass(Vector4Int other)
	{
		return other;
	}

	private static Quaternion QuaternionBypass(Quaternion other)
	{
		return other;
	}

	private static Color ColorBypass(Color other)
	{
		return other;
	}

	private static Matrix4x4 MatrixByPass(Matrix4x4 other)
	{
		return other;
	}

	private static float FloatBypass(float other)
	{
		return other;
	}

	private static int IntBypass(int other)
	{
		return other;
	}

	private static byte ByteBypass(byte other)
	{
		return other;
	}

	private static int FloatToInt(float other)
	{
		return (int)other;
	}

	private static float IntToFloat(int other)
	{
		return other;
	}

	private static int ByteToInt(byte other)
	{
		return other;
	}

	private static byte IntToByte(int other)
	{
		return (byte)other;
	}

	private static Color Vector3ToColor(Vector3 other)
	{
		return new Color(other.x, other.y, other.z, 1f);
	}

	private static Vector3 ColorToVector3(Color other)
	{
		return new Vector3(other.r, other.g, other.b);
	}

	private static Color Vector4ToColor(Vector4 other)
	{
		return new Color(other.x, other.y, other.z, other.w);
	}

	private static Vector4 ColorToVector4(Color other)
	{
		return new Vector4(other.r, other.g, other.b, other.a);
	}

	private static Quaternion Vector4ToQuaternion(Vector4 other)
	{
		return new Quaternion(other.x, other.y, other.z, other.w);
	}

	private static Vector4 QuaternionToVector4(Quaternion other)
	{
		return new Vector4(other.x, other.y, other.z, other.w);
	}

	private static Vector4Int Vector4ToVector4Int(Vector4 other)
	{
		return new Vector4Int((int)other.x, (int)other.y, (int)other.z, (int)other.w);
	}

	private static Vector4 Vector4IntToVector4(Vector4Int other)
	{
		return new Vector4(other.x, other.y, other.z, other.w);
	}

	public static TOut GetValue<TIn, TOut>(TIn value)
	{
		TypeKey key = new TypeKey(typeof(TIn), typeof(TOut));
		if (Converters.TryGetValue(key, out var value2))
		{
			return ((Func<TIn, TOut>)value2)(value);
		}
		return (TOut)Convert.ChangeType(value, typeof(TOut));
	}
}
