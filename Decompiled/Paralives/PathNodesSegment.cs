using System.Collections.Generic;
using UnityEngine;

public class PathNodesSegment
{
	public Vector3 StartPosition;

	public List<PathNode> Nodes;

	public bool CanUseStartStep = true;

	public bool CanUseStopStep = true;

	public bool EndsExactlyOnNode = true;

	public bool UseGroundMovement = true;

	public bool UseStartStep = true;

	public bool UseStopStep = true;
}
