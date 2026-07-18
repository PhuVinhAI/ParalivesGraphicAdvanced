using System.Collections.Generic;

namespace BrightBit.Geometry;

public class EdgeComparer : IComparer<SweepEvent>
{
	private static EndpointComparer comparer = new EndpointComparer();

	public int Compare(SweepEvent e1, SweepEvent e2)
	{
		if (e1 == e2)
		{
			return 0;
		}
		if (!e1.IsCollinearTo(e2))
		{
			if (e1.Point == e2.Point)
			{
				if (!e1.IsLeftSide(e2.Other.Point))
				{
					return 1;
				}
				return -1;
			}
			if (comparer.Compare(e1, e2) < 0)
			{
				if (!e1.IsLeftSide(e2.Point))
				{
					return 1;
				}
				return -1;
			}
			if (e2.IsLeftSide(e1.Point))
			{
				return 1;
			}
			return -1;
		}
		return comparer.Compare(e1, e2);
	}
}
