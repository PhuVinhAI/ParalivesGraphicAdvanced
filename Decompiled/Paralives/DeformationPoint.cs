using Unity.Mathematics;

public struct DeformationPoint
{
	public bool HasData;

	public float2 UVCoords;

	public int2 TextureCoords;

	public float3 DeformationDelta;
}
