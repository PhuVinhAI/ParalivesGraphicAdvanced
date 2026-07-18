using Unity.Collections;

public struct DeformationMapData
{
	[ReadOnly]
	public float SliderValue;

	[ReadOnly]
	public float DeformationMultiplier;

	[ReadOnly]
	public int StartingIndex;

	[ReadOnly]
	public int Width;

	[ReadOnly]
	public int Height;

	[ReadOnly]
	public int CroppedWidth;

	[ReadOnly]
	public int CroppedHeight;

	[ReadOnly]
	public int MinX;

	[ReadOnly]
	public int MinY;

	[ReadOnly]
	public int MaxX;

	[ReadOnly]
	public int MaxY;
}
