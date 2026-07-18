using Setting;

public class SkillLevelingUpForDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetCharacterMemoryLogSaveData memoryLogSaveDatum in _assetManager.GetCharacter(data.CharacterGUID).Data.MemoryLogSaveData)
		{
			if (memoryLogSaveDatum.MemoryLogType == MemoryLogType.IsLearningSkill && memoryLogSaveDatum.EndTime == ParaTime.TotalMinutes && (memoryLogSaveDatum.Data.SkillGUID == requirement.Skill || requirement.Skill == 0L))
			{
				return ComparaisonService.Compare(requirement.Rule, memoryLogSaveDatum.EndTime - memoryLogSaveDatum.StartTime, requirement.Value);
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && (assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill || requirement.Skill == 0L))
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
				break;
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return $"Has been learning [any] skill for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		if (skillByGUID == null)
		{
			return $"Has been learning [NULL] skill for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
		}
		return $"Has been learning [{skillByGUID.DisplayName}] skill for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
	}
}
