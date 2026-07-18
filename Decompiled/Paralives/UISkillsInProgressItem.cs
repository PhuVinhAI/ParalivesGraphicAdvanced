using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UISkillsInProgressItem : UIListItemBase
{
	[Header("References")]
	public UIList ProgressList;

	public TranslatedText SkillLabel;

	private List<(int index, SkillBurstCharacterData data)> _burstData = new List<(int, SkillBurstCharacterData)>();

	private ulong _skillGUID;

	public void UpdateSkillItem(Skills setting, ulong skillGUID, List<AssetCharacter> characters)
	{
		_skillGUID = skillGUID;
		Skill skillData = setting.GetSkillByGUID(skillGUID);
		SkillLabel.Key = "SkillName_" + skillData.DisplayName;
		int num = 0;
		foreach (AssetCharacter character2 in characters)
		{
			AssetCharacter character = character2;
			UISkillsInProgressBar itemAtIndex = ProgressList.GetItemAtIndex<UISkillsInProgressBar>(num);
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skillGUID);
			float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(character, skillGUID);
			(bool, float, bool) characterIsLevelingSkillAndSpeed = SkillManager.Instance.GetCharacterIsLevelingSkillAndSpeed(character, skillGUID);
			bool item = characterIsLevelingSkillAndSpeed.Item1;
			float levelingSpeed = characterIsLevelingSkillAndSpeed.Item2;
			(bool isBurstingSkill, float burstExperience, float burstBegin, int burstLevel) characterIsBurstingSkill = SkillManager.Instance.GetCharacterIsBurstingSkill(character, skillGUID);
			bool item2 = characterIsBurstingSkill.isBurstingSkill;
			float item3 = characterIsBurstingSkill.burstExperience;
			float item4 = characterIsBurstingSkill.burstBegin;
			int item5 = characterIsBurstingSkill.burstLevel;
			float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
			TooltipOpenerNumericBreakdown tooltip = itemAtIndex.ProgressBar.NumericBreakdownTooltip;
			tooltip.enabled = item;
			if (item)
			{
				ShowTooltip();
			}
			itemAtIndex.UpdateSkillItemProgress(characterSkillLevel, characterExperienceInCurrentLevel / experienceNeededToLevelUp, item, levelingSpeed, character.GUID, characters.Count > 1);
			if (item2)
			{
				ShowSkillGainBurst(num, character.GUID, skillGUID, item5, item4, item3);
			}
			num++;
			void ShowTooltip()
			{
				(string, string, (int, string, UITooltipNumericBreakdownColorThemeType)[]) breakdownTooltipData = SkillManager.Instance.GetBreakdownTooltipData(skillData, character);
				tooltip.TextToShow = breakdownTooltipData.Item1;
				if (tooltip.IsTooltipVisible)
				{
					UITooltipNumericBreakdown uITooltipNumericBreakdown = tooltip.UITooltipNumericBreakdown;
					uITooltipNumericBreakdown.RefreshHeader($"{levelingSpeed}", (levelingSpeed > 0f) ? UITooltipNumericBreakdownColorThemeType.Blue : UITooltipNumericBreakdownColorThemeType.Red);
					uITooltipNumericBreakdown.TranslatedTextTitle.Key = breakdownTooltipData.Item2;
					int index = 0;
					(int, string, UITooltipNumericBreakdownColorThemeType)[] item6 = breakdownTooltipData.Item3;
					for (int i = 0; i < item6.Length; i++)
					{
						(int, string, UITooltipNumericBreakdownColorThemeType) tuple = item6[i];
						uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, tuple.Item1, tuple.Item2, tuple.Item3);
					}
					uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
					uITooltipNumericBreakdown.TooltipPlacement.Place(tooltip.RectTransform);
				}
			}
		}
		ProgressList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void ShowSkillGainBurst(int index, ulong character, ulong skillGUID, int startingLevel, float startingExperience, float gainedExperience)
	{
		_skillGUID = skillGUID;
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(skillGUID);
		SkillLabel.Key = "SkillName_" + skillByGUID.DisplayName;
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(startingLevel);
		UISkillsInProgressBar itemAtIndex = ProgressList.GetItemAtIndex<UISkillsInProgressBar>(index);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(character);
		bool flag = false;
		for (int i = 0; i < _burstData.Count; i++)
		{
			if (_burstData[i].index == index)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_burstData.Add((index, new SkillBurstCharacterData
			{
				Character = character2,
				SkillGUID = skillGUID,
				CurrentExperience = startingExperience,
				CurrentLevel = startingLevel,
				ExperienceToGain = gainedExperience
			}));
		}
		itemAtIndex.UpdateSkillItemProgress(startingLevel, startingExperience / experienceNeededToLevelUp, isProgressing: false, 0f, 0uL, showThumbnail: false);
	}

	private void Update()
	{
		if (_burstData == null || _burstData.Count == 0)
		{
			return;
		}
		for (int num = _burstData.Count - 1; num >= 0; num--)
		{
			(int, SkillBurstCharacterData) tuple = _burstData[num];
			SkillBurstCharacterData item = tuple.Item2;
			if (item.ExperienceToGain <= 0f)
			{
				_burstData.RemoveAt(num);
			}
			else
			{
				float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(item.CurrentLevel);
				UISkillsInProgressBar itemAtIndex = ProgressList.GetItemAtIndex<UISkillsInProgressBar>(tuple.Item1);
				item.ExperienceToGain -= 0.1f;
				item.CurrentExperience += 0.1f;
				if (item.CurrentExperience >= SkillManager.Instance.GetExperienceNeededToLevelUp(item.CurrentLevel))
				{
					item.CurrentExperience = 0f;
					item.CurrentLevel++;
					itemAtIndex.UpdateSkillItemProgress(item.CurrentLevel, 0f, isProgressing: false, 0f, 0uL, showThumbnail: false);
				}
				itemAtIndex.UpdateBurst(item.CurrentExperience / experienceNeededToLevelUp);
			}
		}
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_skillGUID, "Skill");
	}
}
