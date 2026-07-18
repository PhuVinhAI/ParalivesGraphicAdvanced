using Setting;

public class UIProfileTraitStatsItem : UIListItemBase
{
	public TranslatedText LabelStatName;

	public UIList JaugeList;

	private ulong _personalityTraitGUID;

	public int Refresh(UIProfileTraitStats uiProfileTraitStats, PersonalityTrait personalityTrait, bool isUpgrade = false)
	{
		_personalityTraitGUID = personalityTrait.GUID;
		if (!LabelStatName.Key.EndsWith(personalityTrait.DisplayName))
		{
			LabelStatName.Key = "Trait_" + personalityTrait.DisplayName;
		}
		int characterTraitPoints = PersonalityManager.Instance.GetCharacterTraitPoints(uiProfileTraitStats.UIProfile.Character, personalityTrait.GUID);
		int points = (isUpgrade ? uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStat : uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStatExtended);
		PersonalityTrait[] array = PersonalityManager.Instance.IsOneOfTheTraitInSameCategoryAtOrAbove(uiProfileTraitStats.UIProfile.Character, personalityTrait.PersonalityTraitCategory, points);
		int num = ((uiProfileTraitStats.UIProfile.IsFirstTimeInCharacterCreator || array.Length == 0) ? uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStat : uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStatExtended);
		for (int i = 0; i < num; i++)
		{
			bool isOn = num - i <= characterTraitPoints;
			if (i == num - 1)
			{
				JaugeList.GetOrReplaceItemAtIndex<UIProfileTraitStatsLimitBar>(i);
				JaugeList.GetOrReplaceItemAtIndex<UIProfileTraitStatsItemJauge>(i + 1).Refresh(isOn, num - i, uiProfileTraitStats, personalityTrait, isUpgrade);
			}
			else
			{
				JaugeList.GetOrReplaceItemAtIndex<UIProfileTraitStatsItemJauge>(i).Refresh(isOn, num - i, uiProfileTraitStats, personalityTrait, isUpgrade);
			}
		}
		JaugeList.DeactivateAndPoolAllItemsAtIndexAndAfter(num + 1);
		return characterTraitPoints;
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_personalityTraitGUID, "Personality Stat");
	}
}
