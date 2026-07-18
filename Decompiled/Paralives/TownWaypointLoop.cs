using System.Collections.Generic;
using UnityEngine;

public class TownWaypointLoop : MonoBehaviour
{
	public List<TownWaypoint> LoopWaypoints = new List<TownWaypoint>();

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 0f, 1f, 1f);
		TownWaypoint townWaypoint = null;
		foreach (TownWaypoint loopWaypoint in LoopWaypoints)
		{
			if (townWaypoint != null)
			{
				Gizmos.DrawLine(loopWaypoint.transform.position + new Vector3(0.7f, 0f, 0.7f), townWaypoint.transform.position + new Vector3(0.7f, 0f, 0.7f));
			}
			townWaypoint = loopWaypoint;
		}
	}
}
