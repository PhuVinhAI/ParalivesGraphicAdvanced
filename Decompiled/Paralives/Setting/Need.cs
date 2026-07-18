using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Need
{
	public bool Enabled = true;

	public ulong GUID;

	[TranslatedText("Need_", "")]
	public string DisplayName;

	[TranslatedText("NeedDescription_", "DisplayName")]
	public ulong Description;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[Header("Alternate Presentations")]
	[Tooltip("If the character meets a requirement in this list (the first requirement met), the need will use the description and icon from that alternate version if available")]
	public NeedAlternatePresentation[] AlternatePresentations;

	[Header("Visibility")]
	[Tooltip("If disabled, this need is only visible when a status effect activates it")]
	public bool ActivatedByDefault = true;

	[Tooltip("If enabled, this need is only visible when critical")]
	public bool ShowOnlyWhenCritical;

	[Tooltip("If enabled, this need is only visible when it is not full")]
	public bool ShowWhenNotFull;

	[Tooltip("If enabled, this need is visible vertically, next to the emotions")]
	public bool ShowVertically;

	[Tooltip("Set to a character when they are created")]
	public float DefaultValue = 10f;

	[Header("Mechanics")]
	public int MaxCap = 10;

	public float BaseReplenishSpeedInUnitsPerHour;

	[Tooltip("If true, the warning treshold multiplier will apply when this need is at the warning stage")]
	public bool UsesWarningMultiplier;

	[VisibilityBasedOnBoolField("UsesWarningMultiplier", true)]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong WarningMultiplierRequirement;

	[Tooltip("If false, the critical treshold multiplier won't apply when this need is critical")]
	public bool UsesCriticalMultiplier = true;

	public string TranslationKey => "Need_" + DisplayName;

	public string DescriptionTranslationKey => "NeedDescription_" + DisplayName;
}
