using System.Collections.Generic;

namespace BrightBit.Geometry;

public class EndpointComparer : IComparer<SweepEvent>
{
	public int Compare(SweepEvent e1, SweepEvent e2)
	{
		if (e1.Point.x < e2.Point.x)
		{
			return -1;
		}
		if (e1.Point.x > e2.Point.x)
		{
			return 1;
		}
		if (e1.Point.y < e2.Point.y)
		{
			return -1;
		}
		if (e1.Point.y > e2.Point.y)
		{
			return 1;
		}
		if (e1.Left != e2.Left)
		{
			if (e1.Left)
			{
				return 1;
			}
			return -1;
		}
		if (!e1.IsLeftSide(e2.Other.Point))
		{
			return 1;
		}
		return -1;
	}
}
