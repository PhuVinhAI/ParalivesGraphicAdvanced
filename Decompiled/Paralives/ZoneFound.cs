using System.Collections.Generic;
using UnityEngine;

public class ZoneFound
{
	private Vector3 _center;

	private bool _centerSet;

	public List<NodeObject> Nodes;

	public bool IsGlobal;

	public int LayerIndex;

	public Vector3 Center
	{
		get
		{
			if (!_centerSet)
			{
				_centerSet = true;
				_center = ZoneManager.Instance.GetAveragePosition(Nodes);
			}
			return _center;
		}
	}

	public bool FoundPerfectZoneMatch { get; set; }

	public bool FoundPartialZoneMatch { get; set; }

	public bool MatchesOtherZone(ZoneFound otherZone)
	{
		if (otherZone.IsGlobal != IsGlobal)
		{
			return false;
		}
		if (otherZone.LayerIndex != LayerIndex)
		{
			return false;
		}
		foreach (NodeObject node in otherZone.Nodes)
		{
			if (!Nodes.Contains(node))
			{
				return false;
			}
		}
		foreach (NodeObject node2 in Nodes)
		{
			if (!otherZone.Nodes.Contains(node2))
			{
				return false;
			}
		}
		return true;
	}
}
