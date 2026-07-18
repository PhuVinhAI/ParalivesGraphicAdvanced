using System;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXMatrixBuffer
{
	private const int MatrixCount = 32;

	private readonly float[][] _matrixPool = new float[32][];

	private int _matrixIndex;

	public float[] Identity
	{
		get
		{
			float[] obj = _matrixPool[_matrixIndex++ % 32];
			obj[0] = 1f;
			obj[1] = 0f;
			obj[2] = 0f;
			obj[3] = 0f;
			obj[4] = 0f;
			obj[5] = 1f;
			obj[6] = 0f;
			obj[7] = 0f;
			obj[8] = 0f;
			obj[9] = 0f;
			obj[10] = 1f;
			obj[11] = 0f;
			obj[12] = 0f;
			obj[13] = 0f;
			obj[14] = 0f;
			obj[15] = 1f;
			return obj;
		}
	}

	public FBXMatrixBuffer()
	{
		for (int i = 0; i < 32; i++)
		{
			_matrixPool[i] = new float[16];
		}
	}

	public float[] Scale(Vector3 vector)
	{
		float[] identity = Identity;
		identity[0] = vector.x;
		identity[1] = 0f;
		identity[2] = 0f;
		identity[3] = 0f;
		identity[4] = 0f;
		identity[5] = vector.y;
		identity[6] = 0f;
		identity[7] = 0f;
		identity[8] = 0f;
		identity[9] = 0f;
		identity[10] = vector.z;
		identity[11] = 0f;
		identity[12] = 0f;
		identity[13] = 0f;
		identity[14] = 0f;
		identity[15] = 1f;
		return identity;
	}

	public float[] Translate(Vector3 vector)
	{
		float[] identity = Identity;
		identity[0] = 1f;
		identity[1] = 0f;
		identity[2] = 0f;
		identity[3] = 0f;
		identity[4] = 0f;
		identity[5] = 1f;
		identity[6] = 0f;
		identity[7] = 0f;
		identity[8] = 0f;
		identity[9] = 0f;
		identity[10] = 1f;
		identity[11] = 0f;
		identity[12] = vector.x;
		identity[13] = vector.y;
		identity[14] = vector.z;
		identity[15] = 1f;
		return identity;
	}

	public float[] Rotate(Quaternion q)
	{
		float[] identity = Identity;
		if (float.IsNaN(q.x) || float.IsNaN(q.y) || float.IsNaN(q.z) || float.IsNaN(q.w))
		{
			return identity;
		}
		float num = q.x * 2f;
		float num2 = q.y * 2f;
		float num3 = q.z * 2f;
		float num4 = q.x * num;
		float num5 = q.y * num2;
		float num6 = q.z * num3;
		float num7 = q.x * num2;
		float num8 = q.x * num3;
		float num9 = q.y * num3;
		float num10 = q.w * num;
		float num11 = q.w * num2;
		float num12 = q.w * num3;
		identity[0] = 1f - (num5 + num6);
		identity[1] = num7 + num12;
		identity[2] = num8 - num11;
		identity[3] = 0f;
		identity[4] = num7 - num12;
		identity[5] = 1f - (num4 + num6);
		identity[6] = num9 + num10;
		identity[7] = 0f;
		identity[8] = num8 + num11;
		identity[9] = num9 - num10;
		identity[10] = 1f - (num4 + num5);
		identity[11] = 0f;
		identity[12] = 0f;
		identity[13] = 0f;
		identity[14] = 0f;
		identity[15] = 1f;
		return identity;
	}

	public float[] Invert(float[] m)
	{
		float[] identity = Identity;
		float[] identity2 = Identity;
		identity[0] = m[5] * m[10] * m[15] - m[5] * m[11] * m[14] - m[9] * m[6] * m[15] + m[9] * m[7] * m[14] + m[13] * m[6] * m[11] - m[13] * m[7] * m[10];
		identity[4] = (0f - m[4]) * m[10] * m[15] + m[4] * m[11] * m[14] + m[8] * m[6] * m[15] - m[8] * m[7] * m[14] - m[12] * m[6] * m[11] + m[12] * m[7] * m[10];
		identity[8] = m[4] * m[9] * m[15] - m[4] * m[11] * m[13] - m[8] * m[5] * m[15] + m[8] * m[7] * m[13] + m[12] * m[5] * m[11] - m[12] * m[7] * m[9];
		identity[12] = (0f - m[4]) * m[9] * m[14] + m[4] * m[10] * m[13] + m[8] * m[5] * m[14] - m[8] * m[6] * m[13] - m[12] * m[5] * m[10] + m[12] * m[6] * m[9];
		identity[1] = (0f - m[1]) * m[10] * m[15] + m[1] * m[11] * m[14] + m[9] * m[2] * m[15] - m[9] * m[3] * m[14] - m[13] * m[2] * m[11] + m[13] * m[3] * m[10];
		identity[5] = m[0] * m[10] * m[15] - m[0] * m[11] * m[14] - m[8] * m[2] * m[15] + m[8] * m[3] * m[14] + m[12] * m[2] * m[11] - m[12] * m[3] * m[10];
		identity[9] = (0f - m[0]) * m[9] * m[15] + m[0] * m[11] * m[13] + m[8] * m[1] * m[15] - m[8] * m[3] * m[13] - m[12] * m[1] * m[11] + m[12] * m[3] * m[9];
		identity[13] = m[0] * m[9] * m[14] - m[0] * m[10] * m[13] - m[8] * m[1] * m[14] + m[8] * m[2] * m[13] + m[12] * m[1] * m[10] - m[12] * m[2] * m[9];
		identity[2] = m[1] * m[6] * m[15] - m[1] * m[7] * m[14] - m[5] * m[2] * m[15] + m[5] * m[3] * m[14] + m[13] * m[2] * m[7] - m[13] * m[3] * m[6];
		identity[6] = (0f - m[0]) * m[6] * m[15] + m[0] * m[7] * m[14] + m[4] * m[2] * m[15] - m[4] * m[3] * m[14] - m[12] * m[2] * m[7] + m[12] * m[3] * m[6];
		identity[10] = m[0] * m[5] * m[15] - m[0] * m[7] * m[13] - m[4] * m[1] * m[15] + m[4] * m[3] * m[13] + m[12] * m[1] * m[7] - m[12] * m[3] * m[5];
		identity[14] = (0f - m[0]) * m[5] * m[14] + m[0] * m[6] * m[13] + m[4] * m[1] * m[14] - m[4] * m[2] * m[13] - m[12] * m[1] * m[6] + m[12] * m[2] * m[5];
		identity[3] = (0f - m[1]) * m[6] * m[11] + m[1] * m[7] * m[10] + m[5] * m[2] * m[11] - m[5] * m[3] * m[10] - m[9] * m[2] * m[7] + m[9] * m[3] * m[6];
		identity[7] = m[0] * m[6] * m[11] - m[0] * m[7] * m[10] - m[4] * m[2] * m[11] + m[4] * m[3] * m[10] + m[8] * m[2] * m[7] - m[8] * m[3] * m[6];
		identity[11] = (0f - m[0]) * m[5] * m[11] + m[0] * m[7] * m[9] + m[4] * m[1] * m[11] - m[4] * m[3] * m[9] - m[8] * m[1] * m[7] + m[8] * m[3] * m[5];
		identity[15] = m[0] * m[5] * m[10] - m[0] * m[6] * m[9] - m[4] * m[1] * m[10] + m[4] * m[2] * m[9] + m[8] * m[1] * m[6] - m[8] * m[2] * m[5];
		float num = m[0] * identity[0] + m[1] * identity[4] + m[2] * identity[8] + m[3] * identity[12];
		if (num == 0f)
		{
			throw new Exception("Could not invert matrix");
		}
		num = 1f / num;
		for (int i = 0; i < 16; i++)
		{
			identity2[i] = identity[i] * num;
		}
		return identity2;
	}
}
