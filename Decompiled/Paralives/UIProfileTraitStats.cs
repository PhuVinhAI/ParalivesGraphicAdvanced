using Setting;
using UnityEngine;

public class UIProfileTraitStats : UIListItemBase
{
	[Header("References")]
	public TranslatedText LabelPointsLeft;

	public UIList UIListStatItems;

	public GameObject BackgroundImage;

	public PersonalityTraitCategory PersonalityTraitCategory;

	public UIProfile UIProfile { get; set; }

	public ulong TemporaryPointPersonalityTraitGUID { get; set; }

	public void Refresh(UIProfile uiProfile, PersonalityTraitCategory personalityCategory, bool isBackgroundActive = false, bool isUpgrade = false)
	{
		UIProfile = uiProfile;
		PersonalityTraitCategory = personalityCategory;
		BackgroundImage.SetActive(isBackgroundActive);
		Personalities personalities = Settings.Get<Personalities>();
		int num = 0;
		int num2 = 0;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.Type == PersonalityTraitType.Stat)
			{
				int num3 = UIListStatItems.GetOrReplaceItemAtIndex<UIProfileTraitStatsItem>(num).Refresh(this, personalityTrait, isUpgrade);
				num2 += num3;
				num++;
			}
		}
		UIListStatItems.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		int num4 = PersonalityManager.Instance.GetNumberOfPointsInCategory(personalityCategory, UIProfile.Character) - num2;
		LabelPointsLeft.gameObject.SetActive(UIProfile.IsFirstTimeInCharacterCreator);
		LabelPointsLeft.SetParameters(num4.ToString());
	}

	public bool ApplyPoint()
	{
		if (TemporaryPointPersonalityTraitGUID == 0L)
		{
			return false;
		}
		PersonalityManager.Instance.IncrementCharacterTraitStatPoints(UIProfile.Character, TemporaryPointPersonalityTraitGUID, 1, blockAtCap: true);
		return true;
	}

	public void ReinitPoint()
	{
		TemporaryPointPersonalityTraitGUID = 0uL;
	}
}
