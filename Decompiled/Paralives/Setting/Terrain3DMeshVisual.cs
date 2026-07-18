using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("MeshGUID", "")]
public class Terrain3DMeshVisual
{
	[AutoGUID]
	public ulong GUID;

	public bool Enabled = true;

	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;

	public float PerlinNoiseScale = 0.1f;

	public float PerlinRangeStart;

	public float PerlinRangeEnd = 1f;

	public float3 MinRotation;

	public float3 MaxRotation = new float3(0f, 360f, 0f);

	public float MinScale = 1f;

	public float MaxScale = 1f;

	[Slider(0f, 1f)]
	public float MaxRadiusRatioOffset;

	public Terrain3DMeshVisualRenderDistance RenderDistance = Terrain3DMeshVisualRenderDistance.Medium;

	[Header("Wind")]
	public float WindStrength = 0.1f;

	[Header("Color Spots")]
	public float ColorSpotsScale = 0.02f;

	public float ColorSpotsIntensity = 1.5f;
}
