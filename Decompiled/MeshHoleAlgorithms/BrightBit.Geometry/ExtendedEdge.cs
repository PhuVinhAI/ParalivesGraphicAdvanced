using UnityEngine;

namespace BrightBit.Geometry;

public class ExtendedEdge : Edge
{
	private int OwnerOfFrom;

	private int OwnerOfTo;

	public ExtendedEdge(Vector2 from, Vector2 to)
		: base(from, to)
	{
	}

	public float Length()
	{
		return 0f;
	}
}
