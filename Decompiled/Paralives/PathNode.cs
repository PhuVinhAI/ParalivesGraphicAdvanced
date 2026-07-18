using UnityEngine;

public class PathNode
{
	public Vector3 Position;

	public PathLink Link;

	public bool LinkWasReversed;

	public Option<float> TargetRotation = Option<float>.None;

	public bool ForceUncancellable;

	public bool ForceUseLastAnimationT;

	public ulong TownWaypoint;

	public bool IsTownAutonomyPoint;

	public override string ToString()
	{
		return $"PathNode {Position} {Link}";
	}
}
