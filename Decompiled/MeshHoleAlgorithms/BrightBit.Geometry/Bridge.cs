namespace BrightBit.Geometry;

public class Bridge
{
	public int OwnerFrom { get; set; }

	public int OwnerTo { get; set; }

	public int IndexFrom { get; set; }

	public int IndexTo { get; set; }

	public float Length { get; set; }

	public Bridge(int pointIndexFrom, int pointIndexTo, int ownerFrom, int ownerTo, Polygon p)
	{
		Length = (p.GetPath(ownerTo).GetPoint(pointIndexTo) - p.GetPath(ownerFrom).GetPoint(pointIndexFrom)).sqrMagnitude;
		OwnerFrom = ownerFrom;
		OwnerTo = ownerTo;
		IndexFrom = pointIndexFrom;
		IndexTo = pointIndexTo;
	}
}
