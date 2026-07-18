using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Tag", "")]
public class SkinProperty
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong Tag;

	[VisibilityBasedOnSkinTagBoolField("ShowSkinnedSteps", "Tag")]
	public SkinProperty[] SkinnedSteps;

	[VisibilityBasedOnSkinTagBoolField("ShowMesh", "Tag")]
	[AssetInspector(AssetType.Mesh)]
	public ulong Mesh;

	[VisibilityBasedOnSkinTagBoolField("ShowDetailMap", "Tag")]
	[AssetInspector(AssetType.Texture)]
	public ulong DetailMap;

	[VisibilityBasedOnSkinTagBoolField("ShowDecalMap", "Tag")]
	[AssetInspector(AssetType.Texture)]
	public ulong DecalMap;

	[VisibilityBasedOnSkinTagBoolField("ShowSurfaces", "Tag")]
	public List<SurfaceSkinOverride> Surfaces = new List<SurfaceSkinOverride>();

	[VisibilityBasedOnSkinTagBoolField("ShowFloatValue", "Tag")]
	public float FloatValue;

	[VisibilityBasedOnSkinTagBoolField("ShowStringValue", "Tag")]
	[TranslatedText("Skin_", "")]
	public string StringValue;

	[VisibilityBasedOnSkinTagBoolField("ShowOutcomes", "Tag")]
	public Outcome[] Outcomes;

	[VisibilityBasedOnSkinTagBoolField("ShowCatalogueItem", "Tag")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItem;

	[VisibilityBasedOnSkinTagBoolField("ShowSwatchGroup", "Tag")]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	[VisibilityBasedOnSkinTagBoolField("ShowSwatchGroup", "Tag")]
	public ulong SwatchGUID;

	[VisibilityBasedOnSkinTagBoolField("ShowSizeXY", "Tag")]
	public Vector2 SizeXY;

	[VisibilityBasedOnSkinTagBoolField("ShowSizeXYZ", "Tag")]
	public Vector3 SizeXYZ;

	[VisibilityBasedOnSkinTagBoolField("ShowActionUnit", "Tag")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionUnit;

	[VisibilityBasedOnSkinTagBoolField("ShowAnimationTag", "Tag")]
	[SettingItemReference(typeof(Animations), "AnimationSkinTags", true)]
	public ulong AnimationTag;

	[VisibilityBasedOnSkinTagBoolField("ShowAudioToPlay", "Tag")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioToPlay;

	[VisibilityBasedOnSkinTagBoolField("ShowSkinReference", "Tag")]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong SkinReference;

	[VisibilityBasedOnSkinTagBoolField("ShowSkinReferences", "Tag")]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public UlongAndGuid[] SkinReferences;

	[VisibilityBasedOnSkinTagBoolField("ShowTexture", "Tag")]
	[AssetInspector(AssetType.Texture)]
	public ulong TextureReference;

	[VisibilityBasedOnSkinTagBoolField("ShowTranslation", "Tag")]
	[TranslatedText(null, "")]
	public ulong TranslationReference;

	[VisibilityBasedOnSkinTagBoolField("ShowSkillLevelRequirement", "Tag")]
	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong SkillRequirement;

	[VisibilityBasedOnSkinTagBoolField("ShowSkillLevelRequirement", "Tag")]
	public int SkillLevelRequirement;

	[VisibilityBasedOnSkinTagBoolField("ShowSkillLevelRequirement", "Tag")]
	public bool ShowSkillInUI;

	[VisibilityBasedOnSkinTagBoolField("ShowSuccessRate", "Tag")]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRates", true)]
	public ulong SuccessRate;

	[VisibilityBasedOnSkinTagBoolField("ShowPrice", "Tag")]
	public int Price;
}
