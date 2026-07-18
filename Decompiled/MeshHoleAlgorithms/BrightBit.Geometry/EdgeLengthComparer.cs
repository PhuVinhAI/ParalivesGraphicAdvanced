using System.Collections.Generic;

namespace BrightBit.Geometry;

public class EdgeLengthComparer : IComparer<ExtendedEdge>
{
	public int Compare(ExtendedEdge e1, ExtendedEdge e2)
	{
		if (e1 == e2)
		{
			return 0;
		}
		if (e1.Length() == e2.Length())
		{
			return 0;
		}
		if (!(e1.Length() < e2.Length()))
		{
			return 1;
		}
		return -1;
	}
}
