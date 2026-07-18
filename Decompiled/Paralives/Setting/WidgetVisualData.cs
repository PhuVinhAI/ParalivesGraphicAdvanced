using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class WidgetVisualData
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureGUID;

	public ShaderDefiner ShaderDefiner;

	public Color Color;

	public float3 Offset;

	public float3 Scale = new float3(1f, 1f, 1f);

	public float3 RotationEuler = float3.zero;

	public WidgetAxes WidgetAxes;

	public bool IsBillboard;

	public bool IsSameScaleWithZoomLevel;
}
