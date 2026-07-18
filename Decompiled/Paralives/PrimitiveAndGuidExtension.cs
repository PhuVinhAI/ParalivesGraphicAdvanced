using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public static class PrimitiveAndGuidExtension
{
	public static ulong[] ToUlongArray(this UlongAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		ulong[] array = new ulong[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static int[] ToIntArray(this IntAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		int[] array = new int[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static string[] ToStringArray(this StringAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		string[] array = new string[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static bool[] ToBoolArray(this BoolAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		bool[] array = new bool[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static float[] ToFloatArray(this FloatAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		float[] array = new float[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static float2[] ToFloat2Array(this Float2AndGuid[] source)
	{
		float2[] array = new float2[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static double[] ToDoubleArray(this DoubleAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		double[] array = new double[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Color[] ToColorArray(this ColorAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Color[] array = new Color[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Vector2[] ToVector2Array(this Vector2AndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Vector2[] array = new Vector2[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Vector3[] ToVector3Array(this Vector3AndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Vector3[] array = new Vector3[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Vector4[] ToVector4Array(this Vector4AndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Vector4[] array = new Vector4[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Quaternion[] ToQuaternionArray(this QuaternionAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Quaternion[] array = new Quaternion[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static Rect[] ToRectArray(this RectAndGuid[] source)
	{
		if (source == null)
		{
			return null;
		}
		Rect[] array = new Rect[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	public static List<ulong> ToUlongList(this List<UlongAndGuid> source)
	{
		if (source == null)
		{
			return null;
		}
		List<ulong> list = new List<ulong>(source.Count);
		for (int i = 0; i < source.Count; i++)
		{
			list.Add(source[i]);
		}
		return list;
	}

	public static IEnumerable<ulong> GetEnumerable(this UlongAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<int> GetEnumerable(this IntAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<string> GetEnumerable(this StringAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<bool> GetEnumerable(this BoolAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<float> GetEnumerable(this FloatAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<float2> GetEnumerable(this Float2AndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<double> GetEnumerable(this DoubleAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Color> GetEnumerable(this ColorAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Vector2> GetEnumerable(this Vector2AndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Vector3> GetEnumerable(this Vector3AndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Vector4> GetEnumerable(this Vector4AndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Quaternion> GetEnumerable(this QuaternionAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<Rect> GetEnumerable(this RectAndGuid[] source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Length; i++)
			{
				yield return source[i];
			}
		}
	}

	public static IEnumerable<ulong> GetEnumerable(this List<UlongAndGuid> source)
	{
		if (source != null)
		{
			for (int i = 0; i < source.Count; i++)
			{
				yield return source[i];
			}
		}
	}

	public static bool Contains(this UlongAndGuid[] source, ulong value)
	{
		if (source == null)
		{
			return false;
		}
		for (int i = 0; i < source.Length; i++)
		{
			if (source[i].Value == value)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Contains(this UlongAndGuid[] source, UlongAndGuid value)
	{
		if (source == null)
		{
			return false;
		}
		for (int i = 0; i < source.Length; i++)
		{
			if (source[i].Value == value.Value)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Contains(this List<UlongAndGuid> source, ulong value)
	{
		if (source == null)
		{
			return false;
		}
		for (int i = 0; i < source.Count; i++)
		{
			if (source[i].Value == value)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Contains(this List<UlongAndGuid> source, UlongAndGuid value)
	{
		if (source == null)
		{
			return false;
		}
		for (int i = 0; i < source.Count; i++)
		{
			if (source[i].Value == value.Value)
			{
				return true;
			}
		}
		return false;
	}
}
