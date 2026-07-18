using Setting;

public class UIProfileTraitMixReadonlyItem : UIListItemBase
{
	public TranslatedText LabelTraitCategoryName;

	public TranslatedText LabelTraitName;

	public UIProfileTraitMix UIProfileTraitMix { get; set; }

	public PersonalityTrait PersonalityTrait { get; set; }

	public bool Refresh(UIProfileTraitMix uiProfileTraitMix, PersonalityTrait personalityTrait)
	{
		UIProfileTraitMix = uiProfileTraitMix;
		PersonalityTrait = personalityTrait;
		bool flag = false;
		if (!LabelTraitCategoryName.Key.EndsWith(personalityTrait.DisplayName))
		{
			LabelTraitCategoryName.Key = "Trait_" + personalityTrait.DisplayName;
		}
		if (personalityTrait.Type == PersonalityTraitType.Dropdown)
		{
			flag = true;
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
			PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(num);
			if (personalityTraitByGUID == null)
			{
				return false;
			}
			string displayName = personalityTraitByGUID.DisplayName;
			LabelTraitName.Key = "Trait_" + displayName;
		}
		else if (personalityTrait.Type == PersonalityTraitType.Toggle)
		{
			flag = PersonalityManager.Instance.CharacterHasTrait(UIProfileTraitMix.UIProfile.Character, PersonalityTrait.GUID);
			if (!LabelTraitName.Key.EndsWith(personalityTrait.DisplayName))
			{
				LabelTraitName.Key = "Trait_" + personalityTrait.DisplayName;
			}
		}
		base.gameObject.SetActive(flag);
		return flag;
	}
}
