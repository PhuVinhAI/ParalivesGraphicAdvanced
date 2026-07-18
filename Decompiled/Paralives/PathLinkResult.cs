using UnityEngine;

public struct PathLinkResult(Vector3 from, Vector3 to, bool navMeshLinkReversed, PathLink pathLink)
{
	public Vector3 From = from;

	public Vector3 To = to;

	public bool NavMeshLinkReversed = navMeshLinkReversed;

	public PathLink PathLink = pathLink;
}
