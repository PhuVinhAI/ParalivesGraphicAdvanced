using System;
using UnityEngine;

namespace TriLibCore.General;

[Serializable]
public class HumanLimit
{
	public bool useDefaultValues = true;

	public Vector3 min;

	public Vector3 max;

	public Vector3 center;

	public float axisLength;
}
