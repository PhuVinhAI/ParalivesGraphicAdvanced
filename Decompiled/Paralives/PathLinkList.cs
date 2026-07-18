using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PathLinkList
{
	private const float LinkPointToSegmentPointThreashold = 0.3f;

	private const float LinkPointToSegmentPointThreasholdSquared = 0.09f;

	private List<PathLink> _pathLinks = new List<PathLink>();

	public void Add(PathLink pathLink)
	{
		_pathLinks.Add(pathLink);
	}

	public void Remove(PathLink pathLink)
	{
		_pathLinks.Remove(pathLink);
	}

	public void Add(ItemObjectNavMeshLink itemObjectNavMeshLink)
	{
		_pathLinks.AddUnique(new PathLink
		{
			Link = itemObjectNavMeshLink.Link,
			NavMeshLinkType = itemObjectNavMeshLink.NavMeshLinkType,
			ItemObjectNavMeshLink = itemObjectNavMeshLink
		});
	}

	public void Remove(ItemObjectNavMeshLink itemObjectNavMeshLink)
	{
		_pathLinks.RemoveAll((PathLink x) => x.ItemObjectNavMeshLink == itemObjectNavMeshLink);
	}

	public void Add(ItemObjectDoor itemObjectDoor)
	{
		foreach (NavMeshLink link in itemObjectDoor.Links)
		{
			_pathLinks.AddUnique(PathLink.CreateDoorLink(link, itemObjectDoor));
		}
	}

	public void Remove(ItemObjectDoor itemObjectDoor)
	{
		_pathLinks.RemoveAll((PathLink x) => x.ItemObjectDoors != null && x.ItemObjectDoors.Contains(itemObjectDoor));
	}

	public IEnumerable<PathLink> GetEnumerator()
	{
		foreach (PathLink pathLink in _pathLinks)
		{
			yield return pathLink;
		}
	}

	public void DestroyAllLinks()
	{
		foreach (PathLink pathLink in _pathLinks)
		{
			if (pathLink.Link != null)
			{
				Object.Destroy(pathLink.Link.gameObject);
			}
		}
		_pathLinks.Clear();
	}

	public void Clear()
	{
		_pathLinks.Clear();
	}

	public int Count()
	{
		return _pathLinks.Count;
	}

	public PathLinkResult FindLink(Vector3 from, Vector3 to)
	{
		float num = Vector3.SqrMagnitude(from - to);
		for (int num2 = _pathLinks.Count - 1; num2 >= 0; num2--)
		{
			PathLink pathLink = _pathLinks[num2];
			if (pathLink == null || pathLink.Link == null)
			{
				_pathLinks.RemoveAt(num2);
			}
			else
			{
				float num3 = Vector3.SqrMagnitude(pathLink.Link.startPoint - pathLink.Link.endPoint);
				if (!(Mathf.Abs(num - num3) > 0.18f))
				{
					Vector3 vector = pathLink.Link.transform.rotation * pathLink.Link.startPoint + pathLink.Link.transform.position;
					Vector3 vector2 = pathLink.Link.transform.rotation * pathLink.Link.endPoint + pathLink.Link.transform.position;
					if (Vector3.SqrMagnitude(vector - from) < 0.09f && Vector3.SqrMagnitude(vector2 - to) < 0.09f)
					{
						return new PathLinkResult(from, to, navMeshLinkReversed: false, pathLink);
					}
					if (pathLink.Link.bidirectional && Vector3.SqrMagnitude(vector - to) < 0.09f && Vector3.SqrMagnitude(vector2 - from) < 0.09f)
					{
						return new PathLinkResult(from, to, navMeshLinkReversed: true, pathLink);
					}
				}
			}
		}
		return new PathLinkResult(from, to, navMeshLinkReversed: false, PathLink.CreateWalkLink());
	}
}
