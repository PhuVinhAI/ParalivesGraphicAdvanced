using Setting;
using UnityEngine;

public class ActionPerformedOfSkillForDurationSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Skill))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Actions actions = Settings.Get<Actions>();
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
							assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
							num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
						}
					}
				}
			}
		}
		num = Mathf.Min(num, requirement.TimePeriodSinceInMinutes);
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return "Performing action with [NO SKILL SET]";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		return $"Performing action with {skillByGUID.DisplayName} skill for {requirement.Rule} {requirement.Value} minutes";
	}
}
