using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("TextureGUID", "")]
public class EquipmentTexture
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong MaskTextureGUID;

	public bool AllowsPatterns;

	[SettingItemReference(typeof(Equipment), "ZOrderLayers", true)]
	public ulong ZOrderLayer;

	public bool HasAlternateZOrder;

	[VisibilityBasedOnBoolField("HasAlternateZOrder", true)]
	[SettingItemReference(typeof(Equipment), "ZOrderLayers", true)]
	public ulong AlternateZOrder;

	public ShaderType ShaderType = ShaderType.GrayMask;

	public Color Color = Color.white;

	public TextureType TextureType;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong GlobalColor;

	public bool UseSpecificSwatchColorIndex;

	[VisibilityBasedOnBoolField("UseSpecificSwatchColorIndex", true)]
	public int SpecificSwatchColorIndexToUse;

	public BodySides Side;

	[SettingItemReference(typeof(Equipment), "EquipmentTextureConditions", true)]
	public ulong TextureCondition;

	[VisibilityBasedOnUndefinedUlongField("TextureCondition", false)]
	public bool MustMeetCondition;
}
