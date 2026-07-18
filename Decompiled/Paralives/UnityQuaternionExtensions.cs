using UnityEngine;

public static class UnityQuaternionExtensions
{
	public static bool IsApproximate(this Quaternion q1, Quaternion q2, float precision = 0.0001f)
	{
		return Mathf.Abs(Quaternion.Dot(q1, q2)) >= 1f - precision;
	}
}
