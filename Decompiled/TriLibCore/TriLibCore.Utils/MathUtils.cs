using UnityEngine;

namespace TriLibCore.Utils;

public static class MathUtils
{
	public static readonly Vector3[] Axis = new Vector3[3]
	{
		Vector3.right,
		Vector3.up,
		Vector3.forward
	};

	public static float Blerp(float c00, float c10, float c01, float c11, float tx, float ty)
	{
		return Mathf.Lerp(Mathf.Lerp(c00, c10, tx), Mathf.Lerp(c01, c11, tx), ty);
	}
}
