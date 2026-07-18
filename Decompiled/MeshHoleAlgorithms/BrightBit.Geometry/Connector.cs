using System.Collections.Generic;
using UnityEngine;

namespace BrightBit.Geometry;

public class Connector
{
	public delegate void OnAddEdge(Edge edge);

	private LinkedList<PointChain> openPolygons = new LinkedList<PointChain>();

	private LinkedList<PointChain> closedPolygons = new LinkedList<PointChain>();

	public event OnAddEdge OnAddEdgeEvent;

	public void Add(Edge edge)
	{
		this.OnAddEdgeEvent(edge);
		LinkedListNode<PointChain> linkedListNode = openPolygons.First;
		while (linkedListNode != null)
		{
			LinkedListNode<PointChain> next = linkedListNode.Next;
			PointChain value = linkedListNode.Value;
			if (value.LinkSegment(edge))
			{
				if (value.IsClosed())
				{
					closedPolygons.AddLast(value);
					openPolygons.Remove(linkedListNode);
					return;
				}
				LinkedListNode<PointChain> linkedListNode2 = linkedListNode.Next;
				while (linkedListNode2 != null)
				{
					LinkedListNode<PointChain> next2 = linkedListNode2.Next;
					if (value.LinkPointChain(linkedListNode2.Value))
					{
						openPolygons.Remove(linkedListNode2);
						break;
					}
					linkedListNode2 = next2;
				}
				return;
			}
			linkedListNode = next;
		}
		openPolygons.AddLast(new PointChain(edge));
	}

	public Polygon CreatePolygon()
	{
		Polygon polygon = new Polygon();
		for (LinkedListNode<PointChain> linkedListNode = closedPolygons.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			SimpleClosedPath simpleClosedPath = new SimpleClosedPath(polygon);
			for (LinkedListNode<Vector2> linkedListNode2 = linkedListNode.Value.First; linkedListNode2 != null; linkedListNode2 = linkedListNode2.Next)
			{
				simpleClosedPath.Add(linkedListNode2.Value);
			}
			polygon.Add(simpleClosedPath);
		}
		return polygon;
	}

	private LinkedListNode<PointChain> begin()
	{
		return closedPolygons.First;
	}

	private LinkedListNode<PointChain> end()
	{
		return closedPolygons.Last;
	}

	public void Clear()
	{
		closedPolygons.Clear();
		openPolygons.Clear();
	}

	private int GetNumClosedPolygons()
	{
		return closedPolygons.Count;
	}
}
