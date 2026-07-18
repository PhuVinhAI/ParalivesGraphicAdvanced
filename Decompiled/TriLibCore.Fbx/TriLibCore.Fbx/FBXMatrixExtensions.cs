using UnityEngine;

namespace TriLibCore.Fbx;

public static class FBXMatrixExtensions
{
	public static float[] Multiply(this float[] lhs, float[] rhs, FBXMatrixBuffer matrixBuffer)
	{
		float[] identity = matrixBuffer.Identity;
		identity[0] = lhs[0] * rhs[0] + lhs[4] * rhs[1] + lhs[8] * rhs[2] + lhs[12] * rhs[3];
		identity[4] = lhs[0] * rhs[4] + lhs[4] * rhs[5] + lhs[8] * rhs[6] + lhs[12] * rhs[7];
		identity[8] = lhs[0] * rhs[8] + lhs[4] * rhs[9] + lhs[8] * rhs[10] + lhs[12] * rhs[11];
		identity[12] = lhs[0] * rhs[12] + lhs[4] * rhs[13] + lhs[8] * rhs[14] + lhs[12] * rhs[15];
		identity[1] = lhs[1] * rhs[0] + lhs[5] * rhs[1] + lhs[9] * rhs[2] + lhs[13] * rhs[3];
		identity[5] = lhs[1] * rhs[4] + lhs[5] * rhs[5] + lhs[9] * rhs[6] + lhs[13] * rhs[7];
		identity[9] = lhs[1] * rhs[8] + lhs[5] * rhs[9] + lhs[9] * rhs[10] + lhs[13] * rhs[11];
		identity[13] = lhs[1] * rhs[12] + lhs[5] * rhs[13] + lhs[9] * rhs[14] + lhs[13] * rhs[15];
		identity[2] = lhs[2] * rhs[0] + lhs[6] * rhs[1] + lhs[10] * rhs[2] + lhs[14] * rhs[3];
		identity[6] = lhs[2] * rhs[4] + lhs[6] * rhs[5] + lhs[10] * rhs[6] + lhs[14] * rhs[7];
		identity[10] = lhs[2] * rhs[8] + lhs[6] * rhs[9] + lhs[10] * rhs[10] + lhs[14] * rhs[11];
		identity[14] = lhs[2] * rhs[12] + lhs[6] * rhs[13] + lhs[10] * rhs[14] + lhs[14] * rhs[15];
		identity[3] = lhs[3] * rhs[0] + lhs[7] * rhs[1] + lhs[11] * rhs[2] + lhs[15] * rhs[3];
		identity[7] = lhs[3] * rhs[4] + lhs[7] * rhs[5] + lhs[11] * rhs[6] + lhs[15] * rhs[7];
		identity[11] = lhs[3] * rhs[8] + lhs[7] * rhs[9] + lhs[11] * rhs[10] + lhs[15] * rhs[11];
		identity[15] = lhs[3] * rhs[12] + lhs[7] * rhs[13] + lhs[11] * rhs[14] + lhs[15] * rhs[15];
		return identity;
	}

	public static Matrix4x4 ToMatrix(this float[] m)
	{
		Matrix4x4 result = default(Matrix4x4);
		for (int i = 0; i < 16; i++)
		{
			result[i] = m[i];
		}
		return result;
	}

	public static Vector3 GetMatrixPosition(this float[] m)
	{
		return new Vector3(m[12], m[13], m[14]);
	}

	public static Quaternion GetMatrixRotation(this float[] m, Vector3 s)
	{
		float num = m[0] / s.x;
		float num2 = m[4] / s.y;
		float num3 = m[8] / s.z;
		float num4 = m[1] / s.x;
		float num5 = m[5] / s.y;
		float num6 = m[9] / s.z;
		float num7 = m[2] / s.x;
		float num8 = m[6] / s.y;
		float num9 = m[10] / s.z;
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
			return Quaternion.identity;
		}
		return result;
	}
}
