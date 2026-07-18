using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BrightBit.Geometry;

public class Triangulator
{
	private Connector connector = new Connector();

	private bool IsJoiningHole(SimpleClosedPath path, Edge joiningEdge)
	{
		foreach (Edge item in path.AllEdges())
		{
			if (joiningEdge.GetIntersectionsWith(item).Count > 0 && !item.HasEqualEndpoint(joiningEdge))
			{
				return false;
			}
		}
		return true;
	}

	public Polygon Simplify(Polygon inputPolygon)
	{
		Polygon polygon = new Polygon();
		foreach (SimpleClosedPath item in inputPolygon.Exteriors())
		{
			Vector2 firstPointOnExterior = item.GetPoint(0);
			SimpleClosedPath simpleClosedPath = new SimpleClosedPath(item, polygon);
			foreach (SimpleClosedPath item2 in item.Holes())
			{
				float minDistance = item2.Points().Min((Vector2 p) => Vector2.Distance(firstPointOnExterior, p));
				Vector2 to = (from p in item2.Points()
					where Vector2.Distance(firstPointOnExterior, p) == minDistance
					select p).FirstOrDefault();
				Edge edge = new Edge(firstPointOnExterior, to);
				if (IsJoiningHole(item, edge))
				{
					simpleClosedPath = Join(item, item2, edge);
					continue;
				}
				foreach (Vector2 item3 in item.Points())
				{
					foreach (Vector2 item4 in item2.Points())
					{
						edge = new Edge(item3, item4);
						if (IsJoiningHole(item, edge))
						{
							simpleClosedPath = Join(simpleClosedPath, item2, edge);
						}
					}
				}
			}
			polygon.Add(simpleClosedPath);
		}
		return polygon;
	}

	private SimpleClosedPath Join(SimpleClosedPath exterior, SimpleClosedPath hole, Edge edge)
	{
		connector.Clear();
		connector.Add(new Edge(edge.To, edge.From));
		foreach (Edge item in exterior.OwnEdgesOnly())
		{
			connector.Add(item);
		}
		foreach (Edge item2 in hole.OwnEdgesOnly())
		{
			connector.Add(item2);
		}
		connector.Add(edge);
		return connector.CreatePolygon().GetPath(0);
	}

	private List<int> TriangulateSimpleClosedPath(SimpleClosedPath path)
	{
		List<Vector2> list = new List<Vector2>();
		List<int> list2 = new List<int>();
		int count = list.Count;
		if (count < 3)
		{
			return list2;
		}
		int[] array = new int[count];
		int num = count;
		int num2 = 2 * num;
		int num3 = 0;
		int num4 = num - 1;
		while (num > 2)
		{
			if (num2-- <= 0)
			{
				return list2;
			}
			int num5 = num4;
			if (num <= num5)
			{
				num5 = 0;
			}
			num4 = num5 + 1;
			if (num <= num4)
			{
				num4 = 0;
			}
			int num6 = num4 + 1;
			if (num <= num6)
			{
				num6 = 0;
			}
			if (Snip(num5, num4, num6, num, array, list))
			{
				int item = array[num5];
				int item2 = array[num4];
				int item3 = array[num6];
				list2.Add(item);
				list2.Add(item2);
				list2.Add(item3);
				num3++;
				int num7 = num4;
				for (int i = num4 + 1; i < num; i++)
				{
					array[num7] = array[i];
					num7++;
				}
				num--;
				num2 = 2 * num;
			}
		}
		return list2;
	}

	private bool Snip(int u, int v, int w, int n, int[] V, List<Vector2> points)
	{
		Vector2 a = points[V[u]];
		Vector2 b = points[V[v]];
		Vector2 c = points[V[w]];
		if (Mathf.Epsilon > (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x))
		{
			return false;
		}
		for (int i = 0; i < n; i++)
		{
			if (i != u && i != v && i != w)
			{
				Vector2 p = points[V[i]];
				if (InsideTriangle(a, b, c, p))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool InsideTriangle(Vector2 A, Vector2 B, Vector2 C, Vector2 P)
	{
		float num = C.x - B.x;
		float num2 = C.y - B.y;
		float num3 = A.x - C.x;
		float num4 = A.y - C.y;
		float num5 = B.x - A.x;
		float num6 = B.y - A.y;
		float num7 = P.x - A.x;
		float num8 = P.y - A.y;
		float num9 = P.x - B.x;
		float num10 = P.y - B.y;
		float num11 = P.x - C.x;
		float num12 = P.y - C.y;
		float num13 = num * num10 - num2 * num9;
		float num14 = num5 * num8 - num6 * num7;
		float num15 = num3 * num12 - num4 * num11;
		if (num13 >= 0f && num15 >= 0f)
		{
			return num14 >= 0f;
		}
		return false;
	}
}
