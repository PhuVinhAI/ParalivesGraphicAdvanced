using System.Collections.Generic;

namespace BrightBit.Geometry;

public class BridgeComparer : IComparer<Bridge>
{
	public int Compare(Bridge b1, Bridge b2)
	{
		if (b1 == b2)
		{
			return 0;
		}
		if (b1.Length == b2.Length)
		{
			return 0;
		}
		if (!(b1.Length < b2.Length))
		{
			return 1;
		}
		return -1;
	}
}
