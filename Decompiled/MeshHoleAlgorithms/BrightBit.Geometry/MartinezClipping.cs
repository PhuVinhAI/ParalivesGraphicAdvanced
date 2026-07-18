using System.Collections.Generic;
using BrightBit.Collections;
using UnityEngine;

namespace BrightBit.Geometry;

public class MartinezClipping
{
	private enum Operand
	{
		SUBJECT,
		CLIPPER
	}

	private List<DebugEdge> debugEdges = new List<DebugEdge>();

	public Polygon subject;

	public Polygon clipper;

	private Connector connector = new Connector();

	private AVLTree<SweepEvent> sweepLineEvents = new AVLTree<SweepEvent>(new EdgeComparer());

	private MinHeap<SweepEvent> futureSweepLineEvents = new MinHeap<SweepEvent>(new EndpointComparer());

	private AVLNode<SweepEvent> prevPrev;

	private AVLNode<SweepEvent> left;

	private AVLNode<SweepEvent> prev;

	private AVLNode<SweepEvent> next;

	private EndpointComparer comparer = new EndpointComparer();

	private float minMaxX;

	private Rect bbSubject;

	private Rect bbClipper;

	private static int seCounter = 0;

	private static int counter = 0;

	private static List<Color> colors = new List<Color>
	{
		Color.red,
		Color.green,
		Color.yellow,
		Color.blue
	};

	public List<DebugEdge> DebugLines => debugEdges;

	private void ProcessEdge(Edge edge, Operand o)
	{
		if (!(edge.From == edge.To))
		{
			SweepEvent sweepEvent = new SweepEvent(edge.From, left: true, (int)o, null);
			SweepEvent sweepEvent2 = (sweepEvent.Other = new SweepEvent(edge.To, left: true, (int)o, sweepEvent));
			if (sweepEvent.Point.x < sweepEvent2.Point.x)
			{
				sweepEvent2.Left = false;
			}
			else if (sweepEvent.Point.x > sweepEvent2.Point.x)
			{
				sweepEvent.Left = false;
			}
			else if (sweepEvent.Point.y < sweepEvent2.Point.y)
			{
				sweepEvent2.Left = false;
			}
			else
			{
				sweepEvent.Left = false;
			}
			futureSweepLineEvents.Add(sweepEvent);
			futureSweepLineEvents.Add(sweepEvent2);
		}
	}

	private void PossibleIntersection(SweepEvent e1, SweepEvent e2)
	{
		Edge edge = e1.CreateEdge();
		Edge edge2 = e2.CreateEdge();
		List<Vector2> intersectionsWith = edge.GetIntersectionsWith(edge2);
		if (intersectionsWith.Count == 0 || (intersectionsWith.Count == 1 && e1.HasEqualEndpoint(e2)) || (intersectionsWith.Count == 2 && e1.BelongsToSamePolygonAs(e2)))
		{
			return;
		}
		if (intersectionsWith.Count == 1)
		{
			Vector2 p = intersectionsWith[0];
			if (!e1.IsAnEndpoint(p))
			{
				DivideEdge(e1, p);
			}
			if (!e2.IsAnEndpoint(p))
			{
				DivideEdge(e2, p);
			}
			return;
		}
		List<SweepEvent> list = new List<SweepEvent>();
		if (e1.Point == e2.Point)
		{
			list.Add(null);
		}
		else if (comparer.Compare(e1, e2) > 0)
		{
			list.Add(e2);
			list.Add(e1);
		}
		else
		{
			list.Add(e1);
			list.Add(e2);
		}
		if (e1.Other.Point == e2.Other.Point)
		{
			list.Add(null);
		}
		else if (comparer.Compare(e1.Other, e2.Other) > 0)
		{
			list.Add(e2.Other);
			list.Add(e1.Other);
		}
		else
		{
			list.Add(e1.Other);
			list.Add(e2.Other);
		}
		if (list.Count == 2)
		{
			e1.SetEdgeType(EdgeType.NON_CONTRIBUTING);
			if (e1.InOut == e2.InOut)
			{
				e2.SetEdgeType(EdgeType.SAME_TRANSITION);
			}
			else
			{
				e2.SetEdgeType(EdgeType.DIFFERENT_TRANSITION);
			}
		}
		else if (list.Count == 3)
		{
			list[1].SetEdgeType(EdgeType.NON_CONTRIBUTING);
			int index = ((list[0] == null) ? 2 : 0);
			if (e1.InOut == e2.InOut)
			{
				list[index].Other.Type = EdgeType.SAME_TRANSITION;
			}
			else
			{
				list[index].Other.Type = EdgeType.DIFFERENT_TRANSITION;
			}
			if (list[0] != null)
			{
				DivideEdge(list[0], list[1].Point);
			}
			else
			{
				DivideEdge(list[2].Other, list[1].Point);
			}
		}
		else if (list[0] != list[3].Other)
		{
			list[1].Type = EdgeType.NON_CONTRIBUTING;
			list[2].Type = ((e1.InOut == e2.InOut) ? EdgeType.SAME_TRANSITION : EdgeType.DIFFERENT_TRANSITION);
			DivideEdge(list[0], list[1].Point);
			DivideEdge(list[1], list[2].Point);
		}
		else
		{
			SweepEvent sweepEvent = list[1];
			EdgeType type = (list[1].Other.Type = EdgeType.NON_CONTRIBUTING);
			sweepEvent.Type = type;
			DivideEdge(list[0], list[1].Point);
			list[3].Other.Type = ((e1.InOut == e2.InOut) ? EdgeType.SAME_TRANSITION : EdgeType.DIFFERENT_TRANSITION);
			DivideEdge(list[3].Other, list[2].Point);
		}
	}

	private void DivideEdge(SweepEvent origin, Vector2 p)
	{
		SweepEvent sweepEvent = new SweepEvent(p, left: false, origin.OwningPolygon, origin, origin.Type);
		SweepEvent sweepEvent2 = new SweepEvent(p, left: true, origin.OwningPolygon, origin.Other, origin.Other.Type);
		if (comparer.Compare(sweepEvent2, origin.Other) > 0)
		{
			origin.Other.Left = true;
			sweepEvent2.Left = false;
		}
		origin.Other.Other = sweepEvent2;
		origin.Other = sweepEvent;
		futureSweepLineEvents.Add(sweepEvent2);
		futureSweepLineEvents.Add(sweepEvent);
	}

	private void OnAddEdge(Edge edge)
	{
		debugEdges.Add(new DebugEdge
		{
			Edge = edge,
			Final = true,
			Sign = Color.yellow
		});
	}

	public Polygon Compute(OperationType ot)
	{
		connector.OnAddEdgeEvent += OnAddEdge;
		if (subject == null)
		{
			return clipper;
		}
		if (clipper == null)
		{
			return subject;
		}
		Polygon polygon = new Polygon();
		futureSweepLineEvents.Clear();
		if (subject.GetNumPaths() * clipper.GetNumPaths() == 0)
		{
			if (ot == OperationType.DIFFERENCE)
			{
				polygon = subject;
			}
			if (ot == OperationType.UNION)
			{
				polygon = ((subject.GetNumPaths() == 0) ? clipper : subject);
			}
			return polygon;
		}
		bbSubject = subject.GetBoundingBox();
		bbClipper = clipper.GetBoundingBox();
		if (bbSubject.min.x > bbClipper.max.x || bbSubject.min.y > bbClipper.max.y || bbClipper.min.x > bbSubject.max.x || bbClipper.min.y > bbSubject.max.y)
		{
			if (ot == OperationType.DIFFERENCE)
			{
				polygon = subject;
			}
			if (ot == OperationType.UNION)
			{
				polygon = subject;
				for (int i = 0; i < clipper.GetNumPaths(); i++)
				{
					polygon.Add(clipper.GetPath(i));
				}
			}
			return polygon;
		}
		for (int j = 0; j < subject.GetNumPaths(); j++)
		{
			for (int k = 0; k < subject.GetPath(j).GetNumPoints(); k++)
			{
				ProcessEdge(subject.GetPath(j).GetEdge(k), Operand.SUBJECT);
			}
		}
		for (int l = 0; l < clipper.GetNumPaths(); l++)
		{
			for (int m = 0; m < clipper.GetPath(l).GetNumPoints(); m++)
			{
				ProcessEdge(clipper.GetPath(l).GetEdge(m), Operand.CLIPPER);
			}
		}
		minMaxX = Mathf.Min(bbSubject.max.x, bbClipper.max.x);
		while (!futureSweepLineEvents.IsEmpty())
		{
			SweepEvent sweepEvent = futureSweepLineEvents.ExtractFirst();
			sweepEvent.Number = ++seCounter;
			if (AlreadyFinished(ref polygon, ot, sweepEvent))
			{
				return polygon;
			}
			if (sweepEvent.Left)
			{
				HandleLeftEvent(sweepEvent);
			}
			else
			{
				HandleRightEvent(ot, sweepEvent);
			}
		}
		return connector.CreatePolygon();
	}

	private bool AlreadyFinished(ref Polygon polygon, OperationType ot, SweepEvent currentEvent)
	{
		if ((ot == OperationType.INTERSECTION && currentEvent.Point.x > minMaxX) || (ot == OperationType.DIFFERENCE && currentEvent.Point.x > bbSubject.max.x))
		{
			polygon = connector.CreatePolygon();
			return true;
		}
		if (ot == OperationType.UNION && currentEvent.Point.x > minMaxX)
		{
			if (!currentEvent.Left)
			{
				connector.Add(currentEvent.CreateEdge());
			}
			while (!futureSweepLineEvents.IsEmpty())
			{
				currentEvent = futureSweepLineEvents.ExtractFirst();
				if (!currentEvent.Left)
				{
					connector.Add(currentEvent.CreateEdge());
				}
			}
			polygon = connector.CreatePolygon();
			return true;
		}
		return false;
	}

	private void HandleLeftEvent(SweepEvent currentEvent)
	{
		AVLNode<SweepEvent> aVLNode = (currentEvent.positionInS = sweepLineEvents.Insert(currentEvent));
		prev = aVLNode.GetPredecessor();
		next = aVLNode.GetSuccessor();
		if (prev == null)
		{
			currentEvent.Inside = false;
			currentEvent.InOut = false;
		}
		else if (prev.Value.Type != EdgeType.NORMAL)
		{
			if (prev.Value == sweepLineEvents.GetMin())
			{
				currentEvent.Inside = true;
				currentEvent.InOut = false;
			}
			else
			{
				prevPrev = prev.GetPredecessor();
				if (prev.Value.OwningPolygon == currentEvent.OwningPolygon)
				{
					currentEvent.InOut = !prev.Value.InOut;
					currentEvent.Inside = !prevPrev.Value.InOut;
				}
				else
				{
					currentEvent.InOut = !prevPrev.Value.InOut;
					currentEvent.Inside = !prev.Value.InOut;
				}
			}
		}
		else if (currentEvent.OwningPolygon == prev.Value.OwningPolygon)
		{
			currentEvent.Inside = prev.Value.Inside;
			currentEvent.InOut = !prev.Value.InOut;
		}
		else
		{
			currentEvent.Inside = !prev.Value.InOut;
			currentEvent.InOut = prev.Value.Inside;
		}
		AddDebugEdge(currentEvent);
		if (next != null)
		{
			PossibleIntersection(currentEvent, next.Value);
		}
		if (prev != null)
		{
			PossibleIntersection(prev.Value, currentEvent);
		}
	}

	private void HandleRightEvent(OperationType ot, SweepEvent currentEvent)
	{
		left = currentEvent.Other.positionInS;
		next = left.GetSuccessor();
		prev = left.GetPredecessor();
		switch (currentEvent.Type)
		{
		case EdgeType.NORMAL:
			switch (ot)
			{
			case OperationType.INTERSECTION:
				if (currentEvent.Other.Inside)
				{
					connector.Add(currentEvent.CreateEdge());
				}
				break;
			case OperationType.UNION:
				if (!currentEvent.Other.Inside)
				{
					connector.Add(currentEvent.CreateEdge());
				}
				break;
			case OperationType.DIFFERENCE:
				if ((currentEvent.OwningPolygon == 0 && !currentEvent.Other.Inside) || (currentEvent.OwningPolygon == 1 && currentEvent.Other.Inside))
				{
					connector.Add(currentEvent.CreateEdge());
				}
				break;
			case OperationType.XOR:
				connector.Add(currentEvent.CreateEdge());
				break;
			}
			break;
		case EdgeType.SAME_TRANSITION:
			if (ot == OperationType.INTERSECTION || ot == OperationType.UNION)
			{
				connector.Add(currentEvent.CreateEdge());
			}
			break;
		case EdgeType.DIFFERENT_TRANSITION:
			if (ot == OperationType.DIFFERENCE)
			{
				connector.Add(currentEvent.CreateEdge());
			}
			break;
		}
		AddDebugEdge(currentEvent);
		sweepLineEvents.RemoveAt(left);
		if (next != null && prev != null)
		{
			PossibleIntersection(prev.Value, next.Value);
		}
	}

	private void AddDebugEdge(SweepEvent currentEvent)
	{
		debugEdges.Add(new DebugEdge
		{
			Edge = currentEvent.CreateEdge(),
			InOut = currentEvent.InOut,
			Left = currentEvent.Left,
			Type = currentEvent.Type
		});
	}
}
