using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Article
{
	public ulong GUID;

	[TranslatedText("Article_", "")]
	public string DisplayName;

	public EnumAndGuid<NewspaperLocalizationProperty>[] CustomTranslationParameters;

	public NewspaperArticleImage ImageType;

	[VisibilityBasedOnEnumField("ImageType", 1, false, false)]
	[AssetInspector(AssetType.Texture)]
	public ulong Image;

	[SettingItemReference(typeof(Newspapers), "AllNewspapers", true)]
	public ulong Newspaper;

	public ContextRequirement[] Requirements;

	[Tooltip("Modifiy if requirements should be checked once or once per character/household")]
	public NewspaperLoopContextRequirements LoopRequirements;

	public NewspaperArticleDisplayDimensions DisplayDimensions;

	[SettingItemReference(typeof(Newspapers), "AllNewspaperRarities", true)]
	public ulong Rarity;

	[Header("Action Button")]
	public bool HasActionButton;

	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public bool OverrideClaimButtonText;

	[VisibilityBasedOnBoolField("OverrideClaimButtonText", true)]
	[TranslatedText("NewspaperArticleClaimButton_", "")]
	public string ArticleButtonText;

	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public Outcome[] OnClickOutcomes;

	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public bool ApplyOnCharactersThatMeetRequirements;

	[VisibilityBasedOnBoolField("ApplyOnCharactersThatMeetRequirements", true)]
	public ContextRequirement[] ApplyOutcomeToCharacterWithRequirements;

	[Tooltip("The offer becomes expired if these requirements are met (or expiration date set in the general settings)")]
	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public ContextRequirement[] ExpirationRequirements;

	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public bool CanOnlyClaimOnce;

	[VisibilityBasedOnBoolField("HasActionButton", true)]
	public bool OverrideExpiration;

	[Tooltip("If 0, never expires")]
	[VisibilityBasedOnBoolField("OverrideExpiration", true)]
	public int OverrideExpirationDays;

	public int GetExpirationDays()
	{
		if (OverrideExpiration)
		{
			return OverrideExpirationDays;
		}
		return Settings.Get<Newspapers>().ExpirationDaysForClaimButtons;
	}
}
