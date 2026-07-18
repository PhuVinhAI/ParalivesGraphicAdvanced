using UnityEngine;

namespace TriLibCore.Extensions;

public static class QuaternionExtensions
{
	public static bool IsInvalid(this Quaternion quaternion)
	{
		return (quaternion.x == 0f) & (quaternion.y == 0f) & (quaternion.z == 0f) & (quaternion.w == 0f);
	}
}
