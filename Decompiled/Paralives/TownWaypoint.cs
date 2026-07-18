using System.Collections.Generic;
using UnityEngine;

public class TownWaypoint : MonoBehaviour
{
	public List<TownWaypoint> ConnectedWaypoints = new List<TownWaypoint>();

	public bool IsTownEntryPoint;

	public ulong GUID;

	public bool DijkstraWasVisited { get; set; }

	public float DijkstraTentativeDistance { get; set; }

	public TownWaypoint DijkstraParentNode { get; set; }

	private void OnDrawGizmos()
	{
		if (IsTownEntryPoint)
		{
			Gizmos.color = Color.green;
		}
		else
		{
			Gizmos.color = Color.red;
		}
		Gizmos.DrawSphere(base.transform.position, 1f);
		Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
		foreach (TownWaypoint connectedWaypoint in ConnectedWaypoints)
		{
			Gizmos.DrawLine(base.transform.position, connectedWaypoint.transform.position);
		}
	}
}
