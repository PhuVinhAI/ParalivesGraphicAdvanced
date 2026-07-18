using System;
using Unity.Mathematics;

[Serializable]
public struct HeightSourceData
{
	public float BaseHeight;

	public float StampedHeight;

	public float StampedHeightStrength;

	public float GetComputedHeight()
	{
		return math.lerp(BaseHeight, StampedHeight, StampedHeightStrength);
	}
}
