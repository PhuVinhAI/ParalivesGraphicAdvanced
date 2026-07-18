using System.Collections.Generic;
using UnityEngine;

namespace BrightBit.Geometry;

public class Edge
{
	private const double EPSILON = 1E-08;

	private const double SQUARE_EPSILON = 1E-07;

	private Vector2 from;

	private Vector2 to;

	public Vector2 From
	{
		get
		{
			return from;
		}
		set
		{
			from = value;
		}
	}

	public Vector2 To
	{
		get
		{
			return to;
		}
		set
		{
			to = value;
		}
	}

	public Edge(Vector2 from, Vector2 to)
	{
		this.from = from;
		this.to = to;
	}

	public void ToggleDirection()
	{
		Vector2 vector = from;
		from = to;
		to = vector;
	}

	public bool HasEqualEndpoint(Edge other)
	{
		if (!(from == other.from) && !(from == other.to) && !(to == other.from))
		{
			return to == other.to;
		}
		return true;
	}

	public List<Vector2> GetIntersectionsWith(Edge edge)
	{
		List<Vector2> list = new List<Vector2>(2);
		Vector2 vector = From;
		Vector2 vector2 = edge.From;
		Vector2 vector3 = new Vector2(To.x - vector.x, To.y - vector.y);
		Vector2 vector4 = new Vector2(edge.To.x - vector2.x, edge.To.y - vector2.y);
		Vector2 vector5 = new Vector2(vector2.x - vector.x, vector2.y - vector.y);
		double num = vector3.x * vector4.y - vector3.y * vector4.x;
		double num2 = num * num;
		double num3 = vector3.x * vector3.x + vector3.y * vector3.y;
		double num4 = vector4.x * vector4.x + vector4.y * vector4.y;
		if (num2 > 1E-07 * num3 * num4)
		{
			double num5 = (double)(vector5.x * vector4.y - vector5.y * vector4.x) / num;
			if (num5 < 0.0 || num5 > 1.0)
			{
				return list;
			}
			double num6 = (double)(vector5.x * vector3.y - vector5.y * vector3.x) / num;
			if (num6 < 0.0 || num6 > 1.0)
			{
				return list;
			}
			Vector2 vector6 = new Vector2((float)((double)vector.x + num5 * (double)vector3.x), (float)((double)vector.y + num5 * (double)vector3.y));
			if ((double)Vector2.Distance(vector6, From) < 1E-08)
			{
				vector6 = From;
			}
			if ((double)Vector2.Distance(vector6, To) < 1E-08)
			{
				vector6 = To;
			}
			if ((double)Vector2.Distance(vector6, edge.From) < 1E-08)
			{
				vector6 = edge.From;
			}
			if ((double)Vector2.Distance(vector6, edge.To) < 1E-08)
			{
				vector6 = edge.To;
			}
			list.Add(vector6);
			return list;
		}
		double num7 = vector5.x * vector5.x + vector5.y * vector5.y;
		num = vector5.x * vector3.y - vector5.y * vector3.x;
		if (num * num > 1E-07 * num3 * num7)
		{
			return list;
		}
		double num8 = (double)(vector3.x * vector5.x + vector3.y * vector5.y) / num3;
		double num9 = num8 + (double)(vector3.x * vector4.x + vector3.y * vector4.y) / num3;
		double v = Mathf.Min((float)num8, (float)num9);
		double v2 = Mathf.Max((float)num8, (float)num9);
		double[] array = new double[2];
		int num10 = FindIntersection(0.0, 1.0, v, v2, array);
		if (num10 > 0)
		{
			Vector2 vector7 = new Vector2((float)((double)vector.x + array[0] * (double)vector3.x), (float)((double)vector.y + array[0] * (double)vector3.y));
			if ((double)Vector2.Distance(vector7, From) < 1E-08)
			{
				vector7 = From;
			}
			if ((double)Vector2.Distance(vector7, To) < 1E-08)
			{
				vector7 = To;
			}
			if ((double)Vector2.Distance(vector7, edge.From) < 1E-08)
			{
				vector7 = edge.From;
			}
			if ((double)Vector2.Distance(vector7, edge.To) < 1E-08)
			{
				vector7 = edge.To;
			}
			list.Add(vector7);
			if (num10 > 1)
			{
				list.Add(new Vector2((float)((double)vector.x + array[1] * (double)vector3.x), (float)((double)vector.y + array[1] * (double)vector3.y)));
			}
		}
		return list;
	}

	private int FindIntersection(double u0, double u1, double v0, double v1, double[] w)
	{
		if (u1 < v0 || u0 > v1)
		{
			return 0;
		}
		if (u1 > v0)
		{
			if (u0 < v1)
			{
				w[0] = ((u0 < v0) ? v0 : u0);
				w[1] = ((u1 > v1) ? v1 : u1);
				return 2;
			}
			w[0] = u0;
			return 1;
		}
		w[0] = u1;
		return 1;
	}
}
