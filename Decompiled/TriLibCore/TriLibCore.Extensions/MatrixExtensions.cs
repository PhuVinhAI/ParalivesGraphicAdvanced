using System;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class MatrixExtensions
{
	public static Vector3 GetMatrixPosition(this Matrix4x4 m)
	{
		return m.GetColumn(3);
	}

	public static Quaternion GetMatrixRotation(this Matrix4x4 m, Vector3? scale = null)
	{
		Vector3 vector = scale ?? (m.ValidTRS() ? m.lossyScale : Vector3.one);
		float num = m[0, 0] / vector.x;
		float num2 = m[0, 1] / vector.y;
		float num3 = m[0, 2] / vector.z;
		float num4 = m[1, 0] / vector.x;
		float num5 = m[1, 1] / vector.y;
		float num6 = m[1, 2] / vector.z;
		float num7 = m[2, 0] / vector.x;
		float num8 = m[2, 1] / vector.y;
		float num9 = m[2, 2] / vector.z;
		float num10 = num + num5 + num9;
		float w;
		float x;
		float y;
		float z;
		if (num10 > 0f)
		{
			float num11 = Mathf.Sqrt(num10 + 1f) * 2f;
			w = 0.25f * num11;
			x = (num8 - num6) / num11;
			y = (num3 - num7) / num11;
			z = (num4 - num2) / num11;
		}
		else if (num > num5 && num > num9)
		{
			float num12 = Mathf.Sqrt(1f + num - num5 - num9) * 2f;
			w = (num8 - num6) / num12;
			x = 0.25f * num12;
			y = (num2 + num4) / num12;
			z = (num3 + num7) / num12;
		}
		else if (num5 > num9)
		{
			float num13 = Mathf.Sqrt(1f + num5 - num - num9) * 2f;
			w = (num3 - num7) / num13;
			x = (num2 + num4) / num13;
			y = 0.25f * num13;
			z = (num6 + num8) / num13;
		}
		else
		{
			float num14 = Mathf.Sqrt(1f + num9 - num - num5) * 2f;
			w = (num4 - num2) / num14;
			x = (num3 + num7) / num14;
			y = (num6 + num8) / num14;
			z = 0.25f * num14;
		}
		Quaternion result = new Quaternion(x, y, z, w);
		if (float.IsNaN(result.x) || float.IsNaN(result.y) || float.IsNaN(result.z) || float.IsNaN(result.w))
		{
			return m.rotation;
		}
		return result;
	}

	public static Vector3 GetMatrixScale(this Matrix4x4 m)
	{
		if (!m.ValidTRS())
		{
			return Vector3.one;
		}
		return m.lossyScale;
	}

	public static Matrix4x4 FitToBounds(float fov, Bounds bounds, float distance)
	{
		float num = bounds.extents.magnitude / (2f * Mathf.Tan(0.5f * fov * ((float)Math.PI / 180f))) * distance;
		if (float.IsNaN(num))
		{
			return Matrix4x4.identity;
		}
		Vector3 vector = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z + num);
		return Matrix4x4.TRS(vector, Quaternion.LookRotation((bounds.center - vector).normalized), Vector3.one);
	}

	public static Matrix4x4 RotateX(float degrees)
	{
		float f = (float)Math.PI / 180f * degrees;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m11 = (identity.m22 = Mathf.Cos(f));
		identity.m21 = Mathf.Sin(f);
		identity.m12 = 0f - identity.m21;
		return identity;
	}

	public static Matrix4x4 RotateY(float degrees)
	{
		float f = (float)Math.PI / 180f * degrees;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = (identity.m22 = Mathf.Cos(f));
		identity.m02 = Mathf.Sin(f);
		identity.m20 = 0f - identity.m02;
		return identity;
	}

	public static Matrix4x4 RotateZ(float degrees)
	{
		float f = (float)Math.PI / 180f * degrees;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = (identity.m11 = Mathf.Cos(f));
		identity.m10 = Mathf.Sin(f);
		identity.m01 = 0f - identity.m10;
		return identity;
	}
}
