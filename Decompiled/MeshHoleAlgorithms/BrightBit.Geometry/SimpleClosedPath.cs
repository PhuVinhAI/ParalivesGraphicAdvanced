using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BrightBit.Geometry;

public class SimpleClosedPath
{
	private Polygon owner;

	private List<Vector2> points = new List<Vector2>();

	private List<int> holes = new List<int>();

	private bool isHole;

	private bool alreadyCalled;

	private bool isCounterClockwise;

	public SimpleClosedPath(Polygon owner)
	{
		this.owner = owner;
		isHole = false;
		alreadyCalled = false;
	}

	public SimpleClosedPath(SimpleClosedPath c, Polygon owner)
	{
		this.owner = owner;
		foreach (Vector2 point in c.points)
		{
			points.Add(new Vector2(point.x, point.y));
		}
		foreach (int hole in c.holes)
		{
			holes.Add(hole);
		}
		isHole = c.isHole;
		alreadyCalled = c.alreadyCalled;
		isCounterClockwise = c.isCounterClockwise;
	}

	public IEnumerable<Vector2> Points()
	{
		int i = 0;
		while (i < points.Count)
		{
			yield return points[i];
			int num = i + 1;
			i = num;
		}
	}

	public Vector2 GetPoint(int i)
	{
		return points[i];
	}

	public Edge GetEdge(int i)
	{
		if (i == GetNumPoints() - 1)
		{
			return new Edge(points.Last(), points.First());
		}
		return new Edge(points[i], points[i + 1]);
	}

	public IEnumerable<Edge> OwnEdgesOnly()
	{
		int i = 0;
		while (i < points.Count)
		{
			yield return GetEdge(i);
			int num = i + 1;
			i = num;
		}
	}

	public IEnumerable<Edge> AllEdges()
	{
		foreach (Edge item in OwnEdgesOnly())
		{
			yield return item;
		}
		int i = 0;
		while (i < holes.Count)
		{
			SimpleClosedPath hole = GetHole(i);
			foreach (Edge item2 in hole.OwnEdgesOnly())
			{
				yield return item2;
			}
			int num = i + 1;
			i = num;
		}
	}

	public int GetNumPoints()
	{
		return points.Count;
	}

	public int GetNumEdges()
	{
		return points.Count;
	}

	public Rect GetBoundingBox()
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		foreach (Vector2 point in points)
		{
			if (point.x < num)
			{
				num = point.x;
			}
			if (point.x > num3)
			{
				num3 = point.x;
			}
			if (point.y < num2)
			{
				num2 = point.y;
			}
			if (point.y > num4)
			{
				num4 = point.y;
			}
		}
		return Rect.MinMaxRect(num, num2, num3, num4);
	}

	public void ToggleDirection()
	{
		points.Reverse();
		isCounterClockwise = !isCounterClockwise;
	}

	public bool IsCounterClockwise()
	{
		if (alreadyCalled)
		{
			return isCounterClockwise;
		}
		alreadyCalled = true;
		double num = 0.0;
		for (int i = 0; i < points.Count - 1; i++)
		{
			num += (double)(points[i].x * points[i + 1].y - points[i + 1].x * points[i].y);
		}
		num += (double)(points[points.Count - 1].x * points[0].y - points[0].x * points[points.Count - 1].y);
		return isCounterClockwise = num >= 0.0;
	}

	public bool IsClockwise()
	{
		return !IsCounterClockwise();
	}

	public void SetClockwise()
	{
		if (IsCounterClockwise())
		{
			ToggleDirection();
		}
	}

	public void SetCounterClockwise()
	{
		if (IsClockwise())
		{
			ToggleDirection();
		}
	}

	public void Add(Vector2 point)
	{
		points.Add(point);
	}

	public void Remove(int pointIndex)
	{
		points.RemoveAt(pointIndex);
	}

	public void Clear()
	{
		points.Clear();
		holes.Clear();
	}

	public override string ToString()
	{
		string text = (isHole ? "Hole\t: " : "Exterior\t: ");
		foreach (Vector2 point in points)
		{
			text = text + point.ToString("F2") + "; ";
		}
		return text;
	}

	public IEnumerable<SimpleClosedPath> Holes()
	{
		int i = 0;
		while (i < GetNumHoles())
		{
			yield return GetHole(i);
			int num = i + 1;
			i = num;
		}
	}

	public void AddHole(int i)
	{
		holes.Add(i);
	}

	public int GetNumHoles()
	{
		return holes.Count;
	}

	public SimpleClosedPath GetHole(int i)
	{
		return owner.GetPath(holes[i]);
	}

	public bool IsHole()
	{
		return isHole;
	}

	public void SetHole(bool h)
	{
		isHole = h;
	}
}
