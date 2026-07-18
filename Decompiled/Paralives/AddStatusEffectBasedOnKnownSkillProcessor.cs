using System.Collections.Generic;
using Setting;
using UnityEngine;

public class AddStatusEffectBasedOnKnownSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.StatusEffectGUID == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		float overrideDuration = (outcome.StatusEffectHasOverrideDuration ? outcome.StatusEffectOverrideDuration : (-1f));
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		List<ulong> list = new List<ulong>();
		if (character.Data.Skills.Count == 0)
		{
			return _errorResult;
		}
		AssetCharacterStatusEffectSaveData assetCharacterStatusEffectSaveData = StatusEffectManager.Instance.AddStatusEffectToCharacter(character, outcome.StatusEffectGUID, new AddStatusEffectData
		{
			BrainLogic = data.BrainLogicGUID,
			OverrideDuration = overrideDuration,
			StoryCard = data.StoryCardGUID
		});
		Skills skills = Settings.Get<Skills>();
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			if (skill.TotalExperience != 0f && skills.GetSkillByGUID(skill.Skill).ParentKnowledgeSkill != 0L)
			{
				list.Add(skill.Skill);
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		if (outcome.RandomSeedType != PickSeedType.PureRandom)
		{
			Random.InitState(character.Data.GetRandomSeed(outcome.RandomSeedType));
		}
		assetCharacterStatusEffectSaveData.SkillGUID = list[Random.Range(0, list.Count)];
		Random.InitState(ParaTime.DateTimeNowTicks);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.StatusEffectGUID == 0L)
		{
			return "Add Status Effect [No Status Effect Set] Affecting Random Known Skill";
		}
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
		if (statusEffectByGUID == null)
		{
			return "Add Status Effect [Null] Affecting Random Known Skill";
		}
		return "Add Status Effect " + statusEffectByGUID.DisplayName + " Affecting Random Known Skill";
	}
}
