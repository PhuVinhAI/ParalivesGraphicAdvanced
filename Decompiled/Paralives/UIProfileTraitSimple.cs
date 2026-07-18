using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIProfileTraitSimple : UIListItemBase
{
	[Header("References")]
	public TranslatedText LabelSectionName;

	public UIList UIListTraits;

	public bool HasEvolutions;

	public GameObject BackgroundImage;

	public RectTransform RefreshRect;

	private UIProfileTraitSimpleItem _chosenTraitItem;

	public UIProfile UIProfile { get; set; }

	public PersonalityTraitCategory PersonalityTraitCategory { get; set; }

	public void RefreshAddNewTrait(UIProfile uiProfile, PersonalityTraitCategory personalityCategory)
	{
		UIProfile = uiProfile;
		PersonalityTraitCategory = personalityCategory;
		LabelSectionName.Key = "TraitCategory_" + personalityCategory.DisplayName;
		_chosenTraitItem = UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(0);
		if (_chosenTraitItem.TemporaryChosenTrait == null)
		{
			_chosenTraitItem.Refresh(this, null, isReadOnly: false, isInUpgradeUI: true, isAdd: true);
		}
		else
		{
			_chosenTraitItem.Refresh(this, _chosenTraitItem.TemporaryChosenTrait, isReadOnly: false, isInUpgradeUI: true, isAdd: true);
		}
		UIListTraits.DeactivateAndPoolAllItemsAtIndexAndAfter(1);
	}

	public void RefreshEvolveTrait(UIProfile uiProfile, PersonalityTraitCategory personalityCategory)
	{
		UIProfile = uiProfile;
		PersonalityTraitCategory = personalityCategory;
		LabelSectionName.Key = "TraitCategory_" + personalityCategory.DisplayName;
		Personalities personalities = Settings.Get<Personalities>();
		int index = 0;
		foreach (PersonalityTraitSaveData personalityTrait2 in UIProfile.Character.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait2.PersonalityTrait);
			if (personalityTraitByGUID.Type != PersonalityTraitType.Simple || personalityTraitByGUID.PersonalityTraitCategory != personalityCategory.GUID || (personalityTrait2.Evolutions != null && personalityTrait2.Evolutions.Length == PersonalityManager.Instance.GetNumberOfEvolutionsFromTraitGUID(personalityTrait2.PersonalityTrait) - 1))
			{
				continue;
			}
			UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(index++).Refresh(this, personalityTraitByGUID, isReadOnly: true);
			PersonalityTrait personalityTrait = null;
			foreach (PersonalityTraitSaveData personalityTrait3 in UIProfile.Character.Data.Personality.PersonalityTraits)
			{
				if (personalityTrait3.PersonalityTrait == personalityTraitByGUID.GUID && personalityTrait3.Evolutions != null && personalityTrait3.Evolutions.Length != 0)
				{
					UlongAndGuid[] evolutions = personalityTrait3.Evolutions;
					foreach (UlongAndGuid ulongAndGuid in evolutions)
					{
						personalityTrait = personalities.GetPersonalityTraitByGUID(ulongAndGuid);
						UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(index++).Refresh(this, personalityTrait, isReadOnly: true);
					}
				}
			}
			if (personalityTrait != null)
			{
				_chosenTraitItem = UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(index++);
				_chosenTraitItem.Refresh(this, personalityTrait, isReadOnly: false, isInUpgradeUI: true);
			}
			else
			{
				_chosenTraitItem = UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(index++);
				_chosenTraitItem.Refresh(this, personalityTraitByGUID, isReadOnly: false, isInUpgradeUI: true);
			}
		}
		UIListTraits.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RefreshRect);
	}

	public void Refresh(UIProfile uiProfile, PersonalityTraitCategory personalityCategory, bool isBackgroundActive = false)
	{
		UIProfile = uiProfile;
		PersonalityTraitCategory = personalityCategory;
		BackgroundImage.SetActive(isBackgroundActive);
		LabelSectionName.Key = "TraitCategory_" + personalityCategory.DisplayName;
		Personalities personalities = Settings.Get<Personalities>();
		int num = 0;
		bool flag = PersonalityManager.Instance.CharacterHasTraitInCategory(UIProfile.Character, personalityCategory.GUID);
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.Type == PersonalityTraitType.Simple && personalityTrait.PersonalityTraitCategory == personalityCategory.GUID && PersonalityManager.Instance.CharacterHasTrait(UIProfile.Character, personalityTrait.GUID))
			{
				if (!HasEvolutions)
				{
					UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(num).Refresh(this, personalityTrait);
				}
				else
				{
					UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleWithEvolutionItem>(num).Refresh(this, personalityTrait);
				}
				num++;
			}
		}
		if (!flag)
		{
			if (!HasEvolutions)
			{
				UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleItem>(num++).Refresh(this, null);
			}
			else
			{
				UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitSimpleWithEvolutionItem>(num++).Refresh(this, null);
			}
		}
		UIListTraits.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RefreshRect);
	}

	public void ReinitTemporaryTraitAndPoints()
	{
		foreach (UIListItemBase currentItem in UIListTraits.CurrentItems)
		{
			UIProfileTraitSimpleItem uIProfileTraitSimpleItem = currentItem as UIProfileTraitSimpleItem;
			if (uIProfileTraitSimpleItem != null)
			{
				uIProfileTraitSimpleItem.ReinitTemporaryTraitAndPoints();
			}
		}
	}

	public bool ApplyChosenTrait()
	{
		if (_chosenTraitItem.TemporaryChosenTrait == null)
		{
			return false;
		}
		PersonalityManager.Instance.AddTraitToCharacter(UIProfile.Character, _chosenTraitItem.TemporaryChosenTrait.GUID);
		return true;
	}

	public bool ApplyChosenEvolution()
	{
		if (_chosenTraitItem.TemporaryChosenTrait == null)
		{
			return false;
		}
		PersonalityTrait mainTraitFromEvolution = PersonalityManager.Instance.GetMainTraitFromEvolution(_chosenTraitItem.TemporaryChosenTrait.GUID);
		PersonalityManager.Instance.AddEvolutionTraitToCharacter(UIProfile.Character, mainTraitFromEvolution.GUID, _chosenTraitItem.TemporaryChosenTrait.GUID);
		return true;
	}
}
