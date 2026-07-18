using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferSkillWantForSkillWithLevelMatchingRulesProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		ulong emotionGUID = ((!outcome.IsGenericEmotion) ? outcome.Emotion : WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID));
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, emotionGUID))
		{
			return _errorResult;
		}
		SkillManager instance = SkillManager.Instance;
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(skill.Skill);
			if (!CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, skillByGUID.RestrictedToRequirements))
			{
				continue;
			}
			int characterSkillLevel = instance.GetCharacterSkillLevel(character, skill.Skill);
			if (!outcome.IsSkillRangeValues)
			{
				if (ComparaisonService.Compare(outcome.SkillLevelRule, characterSkillLevel, outcome.SkillLevelValue))
				{
					list.AddUnique(skill.Skill);
				}
			}
			else if (characterSkillLevel >= outcome.StartSkillLevelValue && characterSkillLevel <= outcome.EndSkillLevelValue)
			{
				list.AddUnique(skill.Skill);
			}
		}
		ulong num = 0uL;
		if (list.Count > 0)
		{
			num = list[Random.Range(0, list.Count - 1)];
		}
		if (num == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionGUID, 0uL, num, 0uL, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.IsGenericEmotion ? "on Generic Emotion" : "");
		string text2 = (outcome.IsSkillRangeValues ? $"Between level {outcome.StartSkillLevelValue} and {outcome.EndSkillLevelValue}" : $"With Level {outcome.SkillLevelRule} {outcome.SkillLevelValue}");
		if (outcome.Want == 0L)
		{
			return "Offer Want [...] With Skill " + text2 + " " + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Want [NULL] With Skill " + text2 + " " + text;
		}
		return "Offer Want [" + wantByGUID.DisplayName + "] With Skill " + text2 + " " + text;
	}
}
