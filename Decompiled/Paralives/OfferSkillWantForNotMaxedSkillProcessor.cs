using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferSkillWantForNotMaxedSkillProcessor : OutcomeProcessor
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
		Skills skills = Settings.Get<Skills>();
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			int characterSkillLevel = instance.GetCharacterSkillLevel(character, skill.Skill);
			Skill skillByGUID = skills.GetSkillByGUID(skill.Skill);
			if (skillByGUID != null && CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, skillByGUID.RestrictedToRequirements) && characterSkillLevel < skillByGUID.MaxLevel)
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
		if (outcome.Want == 0L)
		{
			return "Offer Want [...] With Random Unmaxed Skill " + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Want [NULL] With Random Unmaxed Skill " + text;
		}
		return "Offer Want [" + wantByGUID.DisplayName + "] With Random Unmaxed Skill " + text;
	}
}
