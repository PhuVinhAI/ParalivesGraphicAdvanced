using System;
using Unity.Mathematics;

[Serializable]
public class AssetLotGridData
{
	public float2 OffsetFromOrigin = new float2(0f, 0f);

	public float Rotation;

	public float CellDimension;
}
