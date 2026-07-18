using Setting;
using UnityEngine;

public class GroupPerformingActionOfSkillForDurationSinceScoredRatioEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Skill))
		{
			return 0f;
		}
		Actions actions = Settings.Get<Actions>();
		if (data.CharacterGUID == 0L && data.SocialGroupGUID != 0L)
		{
			data.CharacterGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID).CharactersInGroup[0];
		}
		float num = 0f;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action)
			{
				ActionUnit actionByGUID = actions.GetActionByGUID(assetCharacterMemoryLogSaveData.Data.ActionGUID);
				if (actionByGUID.Outcomes != null)
				{
					Outcome[] outcomes = actionByGUID.Outcomes;
					foreach (Outcome outcome in outcomes)
					{
						if (outcome.Type == OutcomeType.GainSkillExperience && outcome.Skill == requirement.Skill)
						{
							num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
						}
					}
				}
			}
		}
		num = Mathf.Min(num, requirement.TimePeriodSinceInMinutes);
		return num / requirement.TimePeriodSinceInMinutes * requirement.Score;
	}
}
