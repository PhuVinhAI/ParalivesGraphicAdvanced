using Setting;
using UnityEngine;

public class UIProfileTraitSimpleWithEvolutionItem : UIListItemBase
{
	public UIList UIListEvolutions;

	public RectTransform ImageContainer;

	public PersonalityTrait PersonalityTrait { get; set; }

	public UIProfileTraitSimple UIProfileTraitSimple { get; set; }

	public void Refresh(UIProfileTraitSimple uiProfileTraitSimple, PersonalityTrait personalityTrait)
	{
		UIProfileTraitSimple = uiProfileTraitSimple;
		PersonalityTrait = personalityTrait;
		Personalities personalities = Settings.Get<Personalities>();
		int num = ((personalityTrait == null) ? 1 : PersonalityManager.Instance.GetNumberOfEvolutionsFromTraitGUID(personalityTrait.GUID));
		UlongAndGuid[] array = new UlongAndGuid[0];
		if (personalityTrait != null)
		{
			foreach (PersonalityTraitSaveData personalityTrait2 in UIProfileTraitSimple.UIProfile.Character.Data.Personality.PersonalityTraits)
			{
				if (personalityTrait2.PersonalityTrait == personalityTrait.GUID)
				{
					array = personalityTrait2.Evolutions;
				}
			}
		}
		for (int i = 0; i < num; i++)
		{
			if (i != 0)
			{
				personalityTrait = ((array == null || array.Length < i) ? null : personalities.GetPersonalityTraitByGUID(array[i - 1]));
			}
			UIListEvolutions.GetOrReplaceItemAtIndex<UIProfileTraitSimpleEvolutionItem>(i).Refresh(uiProfileTraitSimple, personalityTrait);
		}
		UIListEvolutions.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public override void OnF12SearchReferences()
	{
		if (PersonalityTrait != null)
		{
			SettingSearchManager.Instance.CreateRequest(PersonalityTrait.GUID, "Personality Trait");
		}
	}
}
