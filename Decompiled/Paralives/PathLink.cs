using System;
using System.Collections.Generic;
using UnityEngine.AI;

public class PathLink
{
	public NavMeshLink Link;

	public NavMeshLinkType NavMeshLinkType;

	public ItemObjectNavMeshLink ItemObjectNavMeshLink;

	public List<ItemObjectDoor> ItemObjectDoors;

	public static PathLink CreateDoorLink(NavMeshLink link, ItemObjectDoor door)
	{
		return new PathLink
		{
			Link = link,
			NavMeshLinkType = NavMeshLinkType.Door,
			ItemObjectDoors = new List<ItemObjectDoor> { door }
		};
	}

	public static PathLink CreateWalkLink()
	{
		return new PathLink
		{
			Link = null,
			NavMeshLinkType = NavMeshLinkType.Walk
		};
	}

	public override string ToString()
	{
		return NavMeshLinkType switch
		{
			NavMeshLinkType.Walk => "Walk", 
			NavMeshLinkType.Door => "Door " + Link.name, 
			NavMeshLinkType.Ladder => "Ladder " + Link.name, 
			NavMeshLinkType.Stairs => "Stairs " + Link.name, 
			NavMeshLinkType.PlateformStep => "PlateformStep " + Link.name, 
			NavMeshLinkType.WalkSpecial => "WalkSpecial " + Link.name, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
