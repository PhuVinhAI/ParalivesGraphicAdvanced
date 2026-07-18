using System;
using Setting;
using UnityEngine.UI;

public class UIProfilePickPersonalityTraitItem : UIListItemBase
{
	public Image TraitImage;

	public TranslatedText TraitLabel;

	public TooltipOpenerSimple Tooltip;

	private ulong _traitGUID;

	public Action ClickAction { get; private set; }

	public void Refresh(PersonalityTrait trait, Action clickAction)
	{
		_traitGUID = trait.GUID;
		ClickAction = clickAction;
		TraitLabel.Key = "Trait_" + trait.DisplayName;
		TraitImage.sprite = AssetManager.Instance.GetSprite(trait.Icon);
		Tooltip.TranslationKeyOfTextToShow = "TraitDescription_" + trait.DisplayName;
	}

	public void OnClickItem()
	{
		Settings.Get<Audio>().CharacterCreator.AudioPersonalityTraitSelect.Play();
		ClickAction?.Invoke();
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_traitGUID, "Personality Trait");
	}
}
