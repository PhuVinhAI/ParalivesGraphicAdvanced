using Setting;
using TMPro;
using UnityEngine;

public class UICharacterCreatorGenderItem : UIListItemBase
{
	public TextMeshProUGUI Label;

	public TranslatedText TranslationText;

	public ParaButton Button;

	public GameObject DisabledObject;

	public TooltipOpenerSimple Tooltip;

	private Gender _gender;

	private bool _isAdvancedOptionsButton;

	private UICharacterCreator _uiCharacterCreator;

	public void Refresh(UICharacterCreator uiCharacterCreator, Gender gender)
	{
		_isAdvancedOptionsButton = gender == null;
		_uiCharacterCreator = uiCharacterCreator;
		_gender = gender;
		if (gender == null)
		{
			Label.text = "...";
			Tooltip.TranslationKeyOfTextToShow = "UICharacterCreator_AdvancePersonality";
		}
		else
		{
			TranslationText.Key = ((gender.DisplayName.Length == 0) ? " " : ("Gender_Abbreviation_" + gender.DisplayName));
			Tooltip.TranslationKeyOfTextToShow = "Gender_" + gender.DisplayName;
		}
		Button.IsFocused = base.IsOn;
	}

	public void OnClickGender()
	{
		if (_isAdvancedOptionsButton)
		{
			OnOpenAdvancedMenu();
		}
		else
		{
			OnChangeGender();
		}
	}

	private void OnChangeGender()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(_uiCharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID());
		character.Data.Gender = _gender.GUID;
		Actor voiceActorByGUID = VoiceOverManager.Instance.GetVoiceActorByGUID(_gender.DefaultVoiceActor);
		if (voiceActorByGUID != null)
		{
			character.Data.VoiceActor = voiceActorByGUID.GUID;
		}
		character.IsSaveDirty = true;
	}

	private void OnOpenAdvancedMenu()
	{
		_uiCharacterCreator.ToggleAdvanceGenderPanel();
	}
}
