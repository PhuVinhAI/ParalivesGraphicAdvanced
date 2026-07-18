using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIProfileTraitSimpleItem : UIListItemBase
{
	public TranslatedText LabelTraitName;

	public ParaButton ButtonPickOne;

	public ParaButton ButtonWithTrait;

	public Image TraitIcon;

	public PersonalityTrait PersonalityTrait { get; set; }

	public UIProfileTraitSimple UIProfileTraitSimple { get; set; }

	public bool IsInUpgradeUI { get; set; }

	public bool IsAdd { get; set; }

	public PersonalityTrait TemporaryChosenTrait { get; set; }

	public void Refresh(UIProfileTraitSimple uiProfileTraitSimple, PersonalityTrait personalityTrait, bool isReadOnly = false, bool isInUpgradeUI = false, bool isAdd = false)
	{
		UIProfileTraitSimple = uiProfileTraitSimple;
		PersonalityTrait = personalityTrait;
		IsInUpgradeUI = isInUpgradeUI;
		IsAdd = isAdd;
		if (personalityTrait == null || (isInUpgradeUI && TemporaryChosenTrait == null))
		{
			ButtonPickOne.gameObject.SetActive(value: true);
			ButtonWithTrait.gameObject.SetActive(value: false);
			return;
		}
		ButtonPickOne.gameObject.SetActive(value: false);
		ButtonWithTrait.gameObject.SetActive(value: true);
		ButtonWithTrait.enabled = !isReadOnly;
		string text = (isInUpgradeUI ? TemporaryChosenTrait.DisplayName : personalityTrait.DisplayName);
		if (!LabelTraitName.Key.EndsWith(text))
		{
			LabelTraitName.Key = "Trait_" + text;
		}
		Sprite sprite = AssetManager.Instance.GetSprite(personalityTrait.Icon);
		TraitIcon.sprite = ((sprite == null) ? AssetManager.Instance.GetSprite(Settings.Get<Personalities>().DefaultTraitIcon) : sprite);
	}

	public void OnTraitItemClicked()
	{
		Personalities personalities = Settings.Get<Personalities>();
		PersonalityTrait[] array = new PersonalityTrait[0];
		PersonalityTrait[] personalityTraits2;
		if (IsInUpgradeUI)
		{
			if (IsAdd)
			{
				List<PersonalityTrait> list = personalities.PersonalityTraits.ToList();
				List<PersonalityTraitSaveData> personalityTraits = UIProfileTraitSimple.UIProfile.Character.Data.Personality.PersonalityTraits;
				personalityTraits2 = personalities.PersonalityTraits;
				foreach (PersonalityTrait personalityTrait in personalityTraits2)
				{
					foreach (PersonalityTraitSaveData item in personalityTraits)
					{
						if (item.PersonalityTrait == personalityTrait.GUID)
						{
							list.Remove(personalityTrait);
						}
					}
				}
				array = list.ToArray();
			}
			else
			{
				array = PersonalityTrait.ChildrenTraits;
				if (array == null)
				{
					return;
				}
			}
		}
		else
		{
			array = personalities.PersonalityTraits;
		}
		Settings.Get<Audio>().CharacterCreator.AudioPersonalityTraitMenuOpen.Play();
		UIProfilePickPersonalityTrait uiPickTrait = UI.Get<UIProfilePickPersonalityTrait>(0);
		List<(PersonalityTrait, Action)> list2 = new List<(PersonalityTrait, Action)>();
		personalityTraits2 = array;
		foreach (PersonalityTrait personalityTrait2 in personalityTraits2)
		{
			if (!personalityTrait2.Enabled || personalityTrait2.Type != PersonalityTraitType.Simple || personalityTrait2.PersonalityTraitCategory != UIProfileTraitSimple.PersonalityTraitCategory.GUID)
			{
				continue;
			}
			list2.Add((personalityTrait2, delegate
			{
				if (IsInUpgradeUI)
				{
					TemporaryChosenTrait = personalityTrait2;
				}
				else
				{
					PersonalityManager.Instance.RemoveAllTraitsOfCharacterInCategory(UIProfileTraitSimple.UIProfile.Character, UIProfileTraitSimple.PersonalityTraitCategory.GUID);
					PersonalityManager.Instance.AddTraitToCharacter(UIProfileTraitSimple.UIProfile.Character, personalityTrait2.GUID);
				}
				uiPickTrait.Hide();
			}));
		}
		uiPickTrait.Toggle(list2, GetComponent<RectTransform>(), UIProfileTraitSimple.UIProfile.ParentWindow);
	}

	public void ReinitTemporaryTraitAndPoints()
	{
		TemporaryChosenTrait = null;
	}

	public override void OnF12SearchReferences()
	{
		if (IsInUpgradeUI && TemporaryChosenTrait != null)
		{
			SettingSearchManager.Instance.CreateRequest(TemporaryChosenTrait.GUID, "Personality Trait");
		}
		else if (PersonalityTrait != null)
		{
			SettingSearchManager.Instance.CreateRequest(PersonalityTrait.GUID, "Personality Trait");
		}
	}
}
