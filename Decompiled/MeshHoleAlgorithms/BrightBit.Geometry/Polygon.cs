using System.Collections.Generic;
using System.Linq;
using BrightBit.Collections;
using UnityEngine;

namespace BrightBit.Geometry;

public class Polygon
{
	private List<SimpleClosedPath> paths = new List<SimpleClosedPath>();

	private List<int> exteriors = new List<int>();

	public Polygon()
	{
	}

	public Polygon(Polygon p)
	{
		foreach (SimpleClosedPath path in p.paths)
		{
			paths.Add(new SimpleClosedPath(path, this));
		}
	}

	public SimpleClosedPath GetExterior(int i)
	{
		return paths[exteriors[i]];
	}

	public int GetNumExteriors()
	{
		return exteriors.Count;
	}

	public IEnumerable<SimpleClosedPath> Exteriors()
	{
		int i = 0;
		while (i < GetNumExteriors())
		{
			yield return GetExterior(i);
			int num = i + 1;
			i = num;
		}
	}

	public override string ToString()
	{
		string text = "";
		foreach (SimpleClosedPath path in paths)
		{
			text = text + path.ToString() + "\n";
		}
		return text;
	}

	public SimpleClosedPath GetPath(int i)
	{
		return paths[i];
	}

	public int GetNumPaths()
	{
		return paths.Count;
	}

	public int GetNumPoints()
	{
		int num = 0;
		for (int i = 0; i < paths.Count; i++)
		{
			num += paths[i].GetNumPoints();
		}
		return num;
	}

	public Rect GetBoundingBox()
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < paths.Count; i++)
		{
			Rect boundingBox = paths[i].GetBoundingBox();
			if (boundingBox.min.x < num)
			{
				num = boundingBox.min.x;
			}
			if (boundingBox.max.x > num3)
			{
				num3 = boundingBox.max.x;
			}
			if (boundingBox.min.y < num2)
			{
				num2 = boundingBox.min.y;
			}
			if (boundingBox.max.y > num4)
			{
				num4 = boundingBox.max.y;
			}
		}
		return Rect.MinMaxRect(num, num2, num3, num4);
	}

	public void Split(Edge e)
	{
	}

	public void Add(SimpleClosedPath c)
	{
		paths.Add(c);
	}

	public void RemoveLast()
	{
		paths.RemoveAt(paths.Count - 1);
	}

	public void Clear()
	{
		paths.Clear();
	}

	private List<SweepEvent> CreateHoleEvents()
	{
		List<SweepEvent> list = new List<SweepEvent>(GetNumPoints() * 2);
		for (int i = 0; i < paths.Count; i++)
		{
			paths[i].SetCounterClockwise();
			for (int j = 0; j < paths[i].GetNumEdges(); j++)
			{
				Edge edge = paths[i].GetEdge(j);
				if (edge.From.x != edge.To.x)
				{
					SweepEvent sweepEvent = new SweepEvent(edge.From, left: true, i, null);
					SweepEvent sweepEvent2 = (sweepEvent.Other = new SweepEvent(edge.To, left: true, i, sweepEvent));
					list.Add(sweepEvent);
					list.Add(sweepEvent2);
					if (sweepEvent.Point.x < sweepEvent2.Point.x)
					{
						sweepEvent2.Left = false;
						sweepEvent.InOut = false;
					}
					else
					{
						sweepEvent.Left = false;
						sweepEvent2.InOut = true;
					}
				}
			}
		}
		list.Sort(new EndpointComparer());
		return list;
	}

	public void ComputeHoles()
	{
		exteriors.Clear();
		if (GetNumPaths() < 2)
		{
			if (GetNumPaths() == 1 && GetPath(0).IsClockwise())
			{
				GetPath(0).ToggleDirection();
				exteriors.Add(0);
			}
			return;
		}
		List<SweepEvent> list = CreateHoleEvents();
		AVLTree<SweepEvent> aVLTree = new AVLTree<SweepEvent>(new EdgeComparer());
		List<bool> list2 = new List<bool>(Enumerable.Repeat(element: false, GetNumPaths()));
		List<int> list3 = new List<int>(Enumerable.Repeat(-1, GetNumPaths()));
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (num >= GetNumPaths())
			{
				break;
			}
			SweepEvent sweepEvent = list[i];
			if (sweepEvent.Left)
			{
				sweepEvent.positionInS = aVLTree.Insert(sweepEvent);
				if (list2[sweepEvent.OwningPolygon])
				{
					continue;
				}
				list2[sweepEvent.OwningPolygon] = true;
				num++;
				AVLNode<SweepEvent> predecessor = sweepEvent.positionInS.GetPredecessor();
				if (predecessor == null)
				{
					GetPath(sweepEvent.OwningPolygon).SetCounterClockwise();
					exteriors.Add(sweepEvent.OwningPolygon);
					continue;
				}
				SweepEvent value = predecessor.Value;
				if (!value.InOut)
				{
					list3[sweepEvent.OwningPolygon] = value.OwningPolygon;
					GetPath(sweepEvent.OwningPolygon).SetHole(h: true);
					GetPath(value.OwningPolygon).AddHole(sweepEvent.OwningPolygon);
					if (GetPath(value.OwningPolygon).IsCounterClockwise())
					{
						GetPath(sweepEvent.OwningPolygon).SetClockwise();
						continue;
					}
					GetPath(sweepEvent.OwningPolygon).SetCounterClockwise();
					exteriors.Add(sweepEvent.OwningPolygon);
				}
				else if (list3[value.OwningPolygon] != -1)
				{
					list3[sweepEvent.OwningPolygon] = list3[value.OwningPolygon];
					GetPath(sweepEvent.OwningPolygon).SetHole(h: true);
					GetPath(list3[sweepEvent.OwningPolygon]).AddHole(sweepEvent.OwningPolygon);
					if (GetPath(list3[sweepEvent.OwningPolygon]).IsCounterClockwise())
					{
						GetPath(sweepEvent.OwningPolygon).SetClockwise();
						continue;
					}
					GetPath(sweepEvent.OwningPolygon).SetCounterClockwise();
					exteriors.Add(sweepEvent.OwningPolygon);
				}
				else
				{
					GetPath(sweepEvent.OwningPolygon).SetCounterClockwise();
					exteriors.Add(sweepEvent.OwningPolygon);
				}
			}
			else
			{
				aVLTree.Remove(sweepEvent.Other);
			}
		}
	}
}
