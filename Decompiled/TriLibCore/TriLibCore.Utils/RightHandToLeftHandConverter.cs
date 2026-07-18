using UnityEngine;

namespace TriLibCore.Utils;

public static class RightHandToLeftHandConverter
{
	public static Matrix4x4 ConvertMatrix(Matrix4x4 value)
	{
		value.m00 = 0f - value.m00;
		value.m01 = 0f - value.m01;
		value.m02 = 0f - value.m02;
		value.m03 = 0f - value.m03;
		value.m00 = 0f - value.m00;
		value.m10 = 0f - value.m10;
		value.m20 = 0f - value.m20;
		value.m30 = 0f - value.m30;
		return value;
	}

	public static Vector3 ConvertVector(Vector3 value)
	{
		value.x = 0f - value.x;
		return value;
	}

	public static Quaternion ConvertRotation(Quaternion value)
	{
		value.y = 0f - value.y;
		value.z = 0f - value.z;
		return value;
	}

	public static Vector3 ConvertRotation(Vector3 value)
	{
		value.y = 0f - value.y;
		value.z = 0f - value.z;
		return value;
	}

	public static Vector4 ConvertRotation(Vector4 value)
	{
		value.y = 0f - value.y;
		value.z = 0f - value.z;
		return value;
	}
}
