using Setting;
using UnityEngine;

public class UIProfileTraitMix : UIListItemBase
{
	[Header("References")]
	public TranslatedText LabelSectionName;

	public UIList UIListTraits;

	public GameObject BackgroundImage;

	public bool IsReadonly;

	public UIProfile UIProfile { get; set; }

	public PersonalityTraitCategory PersonalityCategory { get; set; }

	public void Refresh(UIProfile uiProfile, PersonalityTraitCategory personalityCategory, bool isBackgroundActive = false)
	{
		UIProfile = uiProfile;
		BackgroundImage.SetActive(isBackgroundActive);
		PersonalityCategory = personalityCategory;
		if (!LabelSectionName.Key.EndsWith(personalityCategory.DisplayName))
		{
			LabelSectionName.Key = "TraitCategory_" + personalityCategory.DisplayName;
		}
		Personalities personalities = Settings.Get<Personalities>();
		int num = 0;
		int num2 = 0;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.Type != PersonalityTraitType.Stat && personalityTrait.Type != PersonalityTraitType.Simple && !personalityTrait.ShowInAdvancedPersonalityPanel)
			{
				if (IsReadonly)
				{
					bool flag = UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitMixReadonlyItem>(num).Refresh(this, personalityTrait);
					num2 += (flag ? 1 : 0);
				}
				else
				{
					UIListTraits.GetOrReplaceItemAtIndex<UIProfileTraitMixItem>(num).Refresh(this, personalityTrait);
				}
				num++;
			}
		}
		UIListTraits.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LabelSectionName.gameObject.SetActive(num2 != 0 || uiProfile.AllowEditingPersonality);
	}
}
