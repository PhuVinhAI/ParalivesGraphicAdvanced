using System.Collections.Generic;
using UnityEngine;

public class NodeAngleSnaps
{
	public bool IsInitialized;

	public NodeObject StartNode;

	public List<(Vector3, float)> AngleSnaps = new List<(Vector3, float)>();
}
