using Setting;
using UnityEngine;

public class HasBeenLearningSkillForTimeInPeriodEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && (requirement.Skill == 0L || assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill))
			{
				if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - requirement.MinutesValue)
				{
					break;
				}
				num += assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(ParaTime.TotalMinutes - requirement.MinutesValue, assetCharacterMemoryLogSaveData.StartTime);
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "Any Skill";
		if (requirement.Skill != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
			text = ((skillByGUID != null) ? skillByGUID.DisplayName : "NULL");
		}
		return $"Has been learning [{text}] for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)} in the last {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
