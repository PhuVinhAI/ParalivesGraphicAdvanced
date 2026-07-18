using BrightBit.Collections;
using UnityEngine;

namespace BrightBit.Geometry;

public class SweepEvent
{
	private Vector2 point;

	private Vector2 uv;

	private int owningPolygon;

	private bool left;

	private bool inside;

	private bool inOut;

	public int Number;

	private EdgeType type;

	private SweepEvent other;

	public AVLNode<SweepEvent> positionInS;

	public int OwningPolygon => owningPolygon;

	public Vector2 Point => point;

	public EdgeType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public bool Inside
	{
		get
		{
			return inside;
		}
		set
		{
			inside = value;
		}
	}

	public bool InOut
	{
		get
		{
			return inOut;
		}
		set
		{
			inOut = value;
		}
	}

	public SweepEvent Other
	{
		get
		{
			return other;
		}
		set
		{
			other = value;
		}
	}

	public bool Left
	{
		get
		{
			return left;
		}
		set
		{
			left = value;
		}
	}

	public override string ToString()
	{
		return Number.ToString();
	}

	public SweepEvent(Vector2 p, bool left, int owningPolygon, SweepEvent other, EdgeType t = EdgeType.NORMAL)
	{
		point = p;
		this.left = left;
		this.owningPolygon = owningPolygon;
		this.other = other;
		type = t;
		positionInS = null;
	}

	public void SetEdgeType(EdgeType et)
	{
		type = et;
		other.type = et;
	}

	public Edge CreateEdge()
	{
		return new Edge(point, other.point);
	}

	public bool BelongsToSamePolygonAs(SweepEvent o)
	{
		return o.owningPolygon == owningPolygon;
	}

	public bool HasEqualEndpoint(SweepEvent other)
	{
		if (!(Point == other.Point))
		{
			return Other.Point == other.Other.Point;
		}
		return true;
	}

	public bool IsAnEndpoint(Vector2 p)
	{
		if (!(Point == p))
		{
			return Other.Point == p;
		}
		return true;
	}

	private float Orientation(Vector2 p0, Vector2 p1, Vector2 p2)
	{
		return (p1.x - p2.x) * (p0.y - p2.y) - (p1.y - p2.y) * (p0.x - p2.x);
	}

	public bool IsLeftSide(Vector2 p)
	{
		if (left)
		{
			return Orientation(point, other.point, p) < 0f;
		}
		return Orientation(other.point, point, p) < 0f;
	}

	public bool IsCollinearTo(SweepEvent se)
	{
		if (Orientation(Point, Other.Point, se.Point) == 0f)
		{
			return Orientation(Point, Other.Point, se.Other.Point) == 0f;
		}
		return false;
	}
}
