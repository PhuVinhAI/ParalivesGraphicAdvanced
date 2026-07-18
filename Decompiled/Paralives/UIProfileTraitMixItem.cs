using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIProfileTraitMixItem : UIListItemBase
{
	public TranslatedText LabelTraitName;

	public ParaToggle Toggle;

	public GameObject Dropdown;

	public TranslatedText DropdownLabelSelectedItem;

	public UIProfileTraitMix UIProfileTraitMix { get; set; }

	public PersonalityTrait PersonalityTrait { get; set; }

	public void Refresh(UIProfileTraitMix uiProfileTraitMix, PersonalityTrait personalityTrait)
	{
		UIProfileTraitMix = uiProfileTraitMix;
		PersonalityTrait = personalityTrait;
		if (!LabelTraitName.Key.EndsWith(personalityTrait.DisplayName))
		{
			LabelTraitName.Key = "Trait_" + personalityTrait.DisplayName;
		}
		Toggle.gameObject.SetActive(personalityTrait.Type == PersonalityTraitType.Toggle);
		if (Toggle.gameObject.activeInHierarchy)
		{
			Toggle.SetIsOnNoCallback(PersonalityManager.Instance.CharacterHasTrait(UIProfileTraitMix.UIProfile.Character, PersonalityTrait.GUID));
		}
		Dropdown.SetActive(personalityTrait.Type == PersonalityTraitType.Dropdown);
		if (!Dropdown.activeInHierarchy)
		{
			return;
		}
		ulong num = 0uL;
		UlongAndGuid[] choices = personalityTrait.Choices;
		foreach (UlongAndGuid ulongAndGuid in choices)
		{
			if (PersonalityManager.Instance.CharacterHasTrait(UIProfileTraitMix.UIProfile.Character, ulongAndGuid))
			{
				num = ulongAndGuid;
			}
		}
		if (num == 0L)
		{
			num = personalityTrait.Choices[0];
		}
		string displayName = Settings.Get<Personalities>().GetPersonalityTraitByGUID(num).DisplayName;
		DropdownLabelSelectedItem.Key = "Trait_" + displayName;
	}

	public void OnToggleClicked()
	{
		PersonalityManager.Instance.ToggleTraitOnCharacter(UIProfileTraitMix.UIProfile.Character, PersonalityTrait.GUID);
	}

	public void OnDropdownClicked()
	{
		Settings.Get<Personalities>();
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		List<ulong> allTraitsInDropdown = new List<ulong>();
		for (int i = 0; i < PersonalityTrait.Choices.Length; i++)
		{
			allTraitsInDropdown.Add(PersonalityTrait.Choices[i]);
		}
		for (int j = 0; j < PersonalityTrait.Choices.Length; j++)
		{
			int num = j;
			UlongAndGuid personalityTraitChoice = PersonalityTrait.Choices[num];
			PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(personalityTraitChoice);
			if (personalityTraitByGUID == null)
			{
				continue;
			}
			string displayName = personalityTraitByGUID.DisplayName;
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("Trait_" + displayName),
				IsOn = PersonalityManager.Instance.CharacterHasTrait(UIProfileTraitMix.UIProfile.Character, personalityTraitChoice),
				ClickAction = delegate
				{
					foreach (ulong item in allTraitsInDropdown)
					{
						PersonalityManager.Instance.RemoveTrait(UIProfileTraitMix.UIProfile.Character, item);
					}
					PersonalityManager.Instance.AddTraitToCharacter(UIProfileTraitMix.UIProfile.Character, personalityTraitChoice);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(UIProfileTraitMix.UIProfile.PlayerOwnerIndex).Show(GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: false, switchDefaultDirection: false, list.ToArray());
		Settings.Get<Audio>().CharacterCreator.AudioPersonalityTraitMenuOpen.Play();
	}

	public override void OnF12SearchReferences()
	{
		if (PersonalityTrait != null)
		{
			SettingSearchManager.Instance.CreateRequest(PersonalityTrait.GUID, "Personality Trait");
		}
	}
}
