using UnityEngine;

public class ItemObjectOffset
{
	public Vector3 OriginalPosition;

	public Vector3 Offset;

	public Vector3 OriginalOffset;

	public override string ToString()
	{
		return $"ItemObjectOffset(OriginalPosition: {OriginalPosition}, Offset: {Offset}, OriginalOffset: {OriginalOffset})";
	}
}
