using System;
using Unity.Mathematics;
using UnityEngine;

public static class QuaternionExtensions
{
	public static bool IsNaN(this Quaternion q)
	{
		if (!float.IsNaN(q.x) && !float.IsNaN(q.y) && !float.IsNaN(q.z))
		{
			return float.IsNaN(q.w);
		}
		return true;
	}

	public static float ComputeXAngle(this quaternion q)
	{
		float y = 2f * (q.value.w * q.value.x + q.value.y * q.value.z);
		float x = 1f - 2f * (q.value.x * q.value.x + q.value.y * q.value.y);
		return math.atan2(y, x);
	}

	public static float ComputeYAngle(this quaternion q)
	{
		float x = 2f * (q.value.w * q.value.y - q.value.z * q.value.x);
		if (math.abs(x) >= 1f)
		{
			return (float)Math.PI / 2f * math.sign(x);
		}
		return math.asin(x);
	}

	public static float ComputeZAngle(this quaternion q)
	{
		float y = 2f * (q.value.w * q.value.z + q.value.x * q.value.y);
		float x = 1f - 2f * (q.value.y * q.value.y + q.value.z * q.value.z);
		return math.atan2(y, x);
	}

	public static float3 CoputeAngles(this quaternion q)
	{
		return new float3(q.ComputeXAngle(), q.ComputeYAngle(), q.ComputeZAngle());
	}

	public static quaternion FromAngles(float3 angles)
	{
		float num = math.cos(angles.z * 0.5f);
		float num2 = math.sin(angles.z * 0.5f);
		float num3 = math.cos(angles.y * 0.5f);
		float num4 = math.sin(angles.y * 0.5f);
		float num5 = math.cos(angles.x * 0.5f);
		float num6 = math.sin(angles.x * 0.5f);
		float4 float5 = default(float4);
		float5.w = num5 * num3 * num + num6 * num4 * num2;
		float5.x = num6 * num3 * num - num5 * num4 * num2;
		float5.y = num5 * num4 * num + num6 * num3 * num2;
		float5.z = num5 * num3 * num2 - num6 * num4 * num;
		return float5;
	}

	public static float SignedAngle(this Quaternion a, Quaternion b, Vector3 axis)
	{
		Vector3 vector = a * axis;
		Vector3 vector2 = b * axis;
		float current = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float target = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
		return Mathf.DeltaAngle(current, target);
	}
}
