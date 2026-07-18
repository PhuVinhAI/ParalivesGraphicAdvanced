using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("DeformationTargetGUID", "")]
public class MeshDeformationSliderItem
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.MeshDeformationTarget)]
	public ulong DeformationTargetGUID;

	public float Multiplier = 1f;

	public bool Invert;

	[Slider(0f, 1f)]
	[Round(2)]
	public float StartRatio;

	[Slider(0f, 1f)]
	[Round(2)]
	public float EndRatio = 1f;

	public Action ActionEquipDeformationMapTexture;

	public Action ActionTestDeformation;

	[Header("Alternate deformation")]
	[Tooltip("If set, this deformation uses a specific alternate deformation, useful if you have painted vertices but still want to use the base deformation")]
	public bool UsesAlternateDeformation;

	[VisibilityBasedOnBoolField("UsesAlternateDeformation", true)]
	[AssetInspector(AssetType.MeshDeformationTarget)]
	public ulong AlternateDeformationGUID;

	[VisibilityBasedOnBoolField("UsesAlternateDeformation", true)]
	public Action ActionEquipAlternateDeformationMapTexture;

	[VisibilityBasedOnBoolField("UsesAlternateDeformation", true)]
	public Action ActionTestAlternateDeformation;
}
