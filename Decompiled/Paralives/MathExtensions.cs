using Unity.Mathematics;
using UnityEngine;

public static class MathExtensions
{
	public static float Flip(this float value, float pivot)
	{
		return pivot - (value - pivot);
	}

	public static Vector2 Flip(this Vector2 value, float pivot)
	{
		value.x = value.x.Flip(pivot);
		value.y = value.y.Flip(pivot);
		return value;
	}

	public static Vector2 Flip(this Vector2 value, float pivot, bool2 flip)
	{
		if (flip.x)
		{
			value.x = value.x.Flip(pivot);
		}
		if (flip.y)
		{
			value.y = value.y.Flip(pivot);
		}
		return value;
	}

	public static float2 Flip(this float2 value, float pivot)
	{
		value.x = value.x.Flip(pivot);
		value.y = value.y.Flip(pivot);
		return value;
	}

	public static float2 Flip(this float2 value, float pivot, bool2 flip)
	{
		if (flip.x)
		{
			value.x = value.x.Flip(pivot);
		}
		if (flip.y)
		{
			value.y = value.y.Flip(pivot);
		}
		return value;
	}

	public static Vector3 Flip(this Vector3 value, float pivot)
	{
		value.x = value.x.Flip(pivot);
		value.y = value.y.Flip(pivot);
		value.z = value.z.Flip(pivot);
		return value;
	}

	public static Vector3 Flip(this Vector3 value, float pivot, bool3 flip)
	{
		if (flip.x)
		{
			value.x = value.x.Flip(pivot);
		}
		if (flip.y)
		{
			value.y = value.y.Flip(pivot);
		}
		if (flip.z)
		{
			value.z = value.z.Flip(pivot);
		}
		return value;
	}

	public static float3 Flip(this float3 value, float pivot)
	{
		value.x = value.x.Flip(pivot);
		value.y = value.y.Flip(pivot);
		value.z = value.z.Flip(pivot);
		return value;
	}

	public static float3 Flip(this float3 value, float pivot, bool3 flip)
	{
		if (flip.x)
		{
			value.x = value.x.Flip(pivot);
		}
		if (flip.y)
		{
			value.y = value.y.Flip(pivot);
		}
		if (flip.z)
		{
			value.z = value.z.Flip(pivot);
		}
		return value;
	}

	public static float GetRatio(this float value, float min, float max)
	{
		return (value - min) / (max - min);
	}

	public static Vector3 PerpendicularXZ(this Vector3 value)
	{
		return new Vector3(value.z, value.y, 0f - value.x);
	}

	public static float RoundDecimal(float value, int decimals)
	{
		float num = Mathf.Pow(10f, decimals);
		return math.round(value * num) / num;
	}

	public static float2 RoundDecimal(float2 value, int decimals)
	{
		float num = Mathf.Pow(10f, decimals);
		return math.round(value * num) / num;
	}

	public static float3 RoundDecimal(float3 value, int decimals)
	{
		float num = Mathf.Pow(10f, decimals);
		return math.round(value * num) / num;
	}

	public static float4 RoundDecimal(float4 value, int decimals)
	{
		float num = Mathf.Pow(10f, decimals);
		return math.round(value * num) / num;
	}

	public static quaternion RoundDecimal(quaternion value, int decimals)
	{
		float num = Mathf.Pow(10f, decimals);
		return math.round(value.value * num) / num;
	}

	public static float Angle(float3 from, float3 to)
	{
		return math.acos(math.dot(from, to) / (math.length(from) * math.length(to)));
	}

	public static float Angle(quaternion from, quaternion to)
	{
		float3 x = math.mul(from, math.forward());
		float3 float5 = math.mul(to, math.forward());
		return math.acos(math.dot(x, float5) / (math.length(x) * math.length(float5)));
	}

	public static float SignedAngle(float3 from, float3 to, float3 axis)
	{
		float num = Angle(from, to);
		float num2 = from.y * to.z - from.z * to.y;
		float num3 = from.z * to.x - from.x * to.z;
		float num4 = from.x * to.y - from.y * to.x;
		float num5 = math.sign(axis.x * num2 + axis.y * num3 + axis.z * num4);
		return num * num5;
	}

	public static Rect GetBoundingRectOfPointsXZ(Vector3[] points)
	{
		Rect result = new Rect
		{
			x = points[0].x,
			y = points[0].z
		};
		for (int i = 0; i < points.Length; i++)
		{
			Vector3 vector = points[i];
			if (vector.x < result.xMin)
			{
				result.xMin = vector.x;
			}
			if (vector.z < result.yMin)
			{
				result.yMin = vector.z;
			}
			if (vector.x > result.xMax)
			{
				result.xMax = vector.x;
			}
			if (vector.z > result.yMax)
			{
				result.yMax = vector.z;
			}
		}
		return result;
	}

	public static bool IsPointInPolygonXZ(Vector3[] polygon, float x, float z)
	{
		bool flag = false;
		int num = polygon.Length - 1;
		for (int i = 0; i < polygon.Length; i++)
		{
			if (((polygon[i].z < z && polygon[num].z >= z) || (polygon[num].z < z && polygon[i].z >= z)) && polygon[i].x + (x - polygon[i].x) / (polygon[num].x - polygon[i].x) * (polygon[num].x - polygon[i].x) < x)
			{
				flag = !flag;
			}
			num = i;
		}
		return flag;
	}

	public static bool IsPointInPolygonXZ2(Vector3[] polygon, float pointX, float pointZ)
	{
		int num = polygon.Length;
		bool flag = false;
		Vector3 vector = polygon[num - 1];
		float x = vector.x;
		float z = vector.z;
		int num2 = 0;
		while (num2 < num)
		{
			float num3 = x;
			float num4 = z;
			Vector3 vector2 = polygon[num2++];
			x = vector2.x;
			z = vector2.z;
			flag ^= ((z > pointZ) ^ (num4 > pointZ)) && pointX - x < (pointZ - z) * (num3 - x) / (num4 - z);
		}
		return flag;
	}

	public static float4 ToFloat4(Color color)
	{
		return new float4(color.r, color.g, color.b, color.a);
	}

	public static float Remap(this float value, float Range1Min, float Range1Max, float Range2Min, float Range2Max)
	{
		float num = Range1Max - Range1Min;
		if (num != 0f)
		{
			return (value - Range1Min) / num * (Range2Max - Range2Min) + Range2Min;
		}
		return 0f;
	}

	public static float Cross(Vector2 value1, Vector2 value2)
	{
		return value2.y * value1.x - value2.x * value1.y;
	}

	public static Vector4 Cross(Vector4 vector1, Vector4 vector2)
	{
		return new Vector4(vector1.y * vector2.z - vector1.z * vector2.y, vector1.z * vector2.x - vector1.x * vector2.z, vector1.x * vector2.y - vector1.y * vector2.x, vector1.w * vector2.w);
	}

	public static float BiliniearInterpolate(float float0, float float1, float float2, float float3, Vector2 t)
	{
		float b = Mathf.Lerp(float1, float2, t.x);
		return Mathf.Lerp(Mathf.Lerp(float0, float3, t.x), b, t.y);
	}

	public static Vector2 BiliniearInterpolate(Vector2 vector0, Vector2 vector1, Vector2 vector2, Vector2 vector3, Vector2 t)
	{
		Vector2 b = Vector2.Lerp(vector1, vector2, t.x);
		return Vector2.Lerp(Vector2.Lerp(vector0, vector3, t.x), b, t.y);
	}

	public static Vector2 BiliniearInterpolate(Vector3 vector0, Vector3 vector1, Vector3 vector2, Vector3 vector3, Vector2 t)
	{
		Vector3 b = Vector3.Lerp(vector1, vector2, t.x);
		return Vector3.Lerp(Vector3.Lerp(vector0, vector3, t.x), b, t.y);
	}

	public static Vector2 BiliniearInterpolate(Vector4 vector0, Vector4 vector1, Vector4 vector2, Vector4 vector3, Vector2 t)
	{
		Vector2 b = Vector2.Lerp(vector1, vector2, t.x);
		return Vector2.Lerp(Vector2.Lerp(vector0, vector3, t.x), b, t.y);
	}

	public static float DistanceXZ(this Vector3 a, Vector3 b)
	{
		float num = a.x - b.x;
		float num2 = a.z - b.z;
		return Mathf.Sqrt(num * num + num2 * num2);
	}
}
