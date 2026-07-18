using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIProfileTraitSimpleEvolutionItem : UIListItemBase
{
	public TranslatedText LabelTraitName;

	public Image TraitIcon;

	public TooltipOpenerSimple Tooltip;

	public Color ColorIconTrait;

	public Color ColorIconTraitLocked;

	public PersonalityTrait PersonalityTrait { get; set; }

	public UIProfileTraitSimple UIProfileTraitSimple { get; set; }

	public void Refresh(UIProfileTraitSimple uiProfileTraitSimple, PersonalityTrait personalityTrait)
	{
		UIProfileTraitSimple = uiProfileTraitSimple;
		PersonalityTrait = personalityTrait;
		Personalities personalities = Settings.Get<Personalities>();
		if (personalityTrait == null)
		{
			TraitIcon.sprite = AssetManager.Instance.GetSprite(personalities.LockedIcon);
			TraitIcon.color = ColorIconTraitLocked;
			LabelTraitName.gameObject.SetActive(value: false);
			Tooltip.TranslationKeyOfTextToShow = "Trait_Locked";
			return;
		}
		if (!LabelTraitName.Key.EndsWith(personalityTrait.DisplayName))
		{
			LabelTraitName.Key = "Trait_" + personalityTrait.DisplayName;
		}
		LabelTraitName.gameObject.SetActive(value: true);
		Sprite sprite = AssetManager.Instance.GetSprite(personalityTrait.Icon);
		TraitIcon.sprite = ((sprite == null) ? AssetManager.Instance.GetSprite(personalities.DefaultTraitIcon) : sprite);
		TraitIcon.color = ColorIconTrait;
		Tooltip.TranslationKeyOfTextToShow = PersonalityTrait.DescriptionTranslationKey;
		Tooltip.SetTranslationParameters(personalityTrait.DescriptionParameters);
	}

	public override void OnF12SearchReferences()
	{
		if (PersonalityTrait != null)
		{
			SettingSearchManager.Instance.CreateRequest(PersonalityTrait.GUID, "Personality Trait");
		}
	}
}
