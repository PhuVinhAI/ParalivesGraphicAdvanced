using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterCreatorTag
{
	public ulong GUID;

	[TranslatedText("CharacterCreatorTag_", "")]
	public string DisplayName;

	[Header("Color and Swatch")]
	[Tooltip("If on, there is a global color associated to this tag and it will be shown in the PAM")]
	public bool IsGlobal;

	[VisibilityBasedOnBoolField("IsGlobal", true)]
	[Tooltip("If not empty, the label in the PAM will be set to this (instead of DisplayName Color)")]
	public string GlobalColorOverrideName;

	[Tooltip("If not empty, the associated global color is actually a reference to another global color and not for this specific tag")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong GlobalColorReferenceOverride;

	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	public SwatchColorZoneCount SwatchColorZoneCount;

	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	public bool HasOverrideColors;

	[VisibilityBasedOnBoolField("HasOverrideColors", true)]
	public GlobalColorOverride[] GlobalColorOverrides;

	[Tooltip("If checked, default opacity will be remapped based on skin color Value (to make Freckles more opaque by default if dark skin color, for example)")]
	public bool DefaultOpacityOverrideBasedOnSkinColor;

	[VisibilityBasedOnBoolField("DefaultOpacityOverrideBasedOnSkinColor", true)]
	public float DefaultOpacityOverrideForPaleSkinTone;

	[VisibilityBasedOnBoolField("DefaultOpacityOverrideBasedOnSkinColor", true)]
	public float DefaultOpacityOverrideForDarkSkinTone;

	[Tooltip("If set, it will color the thumbnail's character with the current sekected skin tone")]
	public bool ColorThumbnailWithSkinTone;

	[Header("Requirements")]
	[Tooltip("If not empty, this tag will only appear if the selected character meets the referenced requirements")]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public UlongAndGuid[] CharacterRequirements;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	public bool CanOnlyEquipOneAtOnce;

	[Tooltip("If set, CanOnlyEquipOneAtOnce will consider parent tags to recursively make sure that only one equipment of this tag can be equipped.")]
	[VisibilityBasedOnBoolField("CanOnlyEquipOneAtOnce", true)]
	public bool CanOnlyEquipOneAtOnceConsiderParentTag = true;

	[Tooltip("Tags in this list will also be considered to make sure that only one equipment from certain tags is equipped.")]
	[VisibilityBasedOnBoolField("CanOnlyEquipOneAtOnce", true)]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] CanOnlyEquipOneAtOnceExtraDependencies;

	public bool SavePresetActivation;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] ChildrenTagsInCharacterCreatorUI;

	[Tooltip("Select the zoom range outside of which clicking on the category will trigger autozoom. A null zoom range will never trigger the autozoom when clicking on this tag.")]
	[SettingItemReference(typeof(CharacterCreatorTags), "AllZoomRanges", true)]
	public ulong ZoomRange;

	public bool IsCloseZoom;

	[Tooltip("When this tag is opened, hide all equipments with a matching tag in this list (including children)")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] HideOtherEquipmentsWhenOpened;

	[Tooltip("Immunes this tag and his children from HideOtherEquipmentsWhenOpened logic")]
	public bool AlwaysVisible;

	public bool ShowLimbSelection;

	public bool MatchByDefault;

	[Tooltip("If set, there will be a checkbox 'MATCH X COLOR' based on the tag")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CanBeAutomaticallyRecoloredByTag;

	[Tooltip("If true, you cannot unequip items in this category and can only select another one.")]
	public bool MustHaveOneEquiped;

	[Tooltip("Which sounds equipments in this tag will make when equipped/unequipped")]
	public AudioEquipmentCategory AudioEquipmentCategory;

	[Tooltip("If true, opening this category in the PAM will show items of children tags")]
	public bool ShowChildCategoryItems;

	[SettingItemReference(typeof(Decals), "DecalSections", true)]
	[Tooltip("If set, opening this category in the PAM will set the decal UI to the selected section")]
	public ulong TagDecalSection;

	[Tooltip("If disabled, the randomize button in the header will be disabled")]
	public bool AllowRandomization = true;

	[Header("Outfits")]
	public bool IsEquippedPerOutfit = true;

	[VisibilityBasedOnBoolField("IsEquippedPerOutfit", true)]
	public bool IgnoreForOutfitType;

	[Header("Animations")]
	public AnimationToPlayOnEquip AnimationToPlayOnTagSelected;

	public AnimationToPlayOnEquip[] AnimationsToPlayOnEquip;

	public string TranslationKey => "CharacterCreatorTag_" + DisplayName;

	public string GetColorHeader()
	{
		if (GlobalColorOverrideName != null && TranslationManager.Has(GlobalColorOverrideName))
		{
			return TranslationManager.Get(GlobalColorOverrideName);
		}
		if (TranslationManager.Has(TranslationKey))
		{
			return TranslationManager.Get(TranslationKey);
		}
		return DisplayName;
	}
}
