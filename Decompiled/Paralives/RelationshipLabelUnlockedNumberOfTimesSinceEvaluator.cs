using Setting;

public class RelationshipLabelUnlockedNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		float num2 = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num3 = character.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.StartTime >= num2 && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.RelationshipLabelUnlocked && (requirement.RelationshipLabel == 0L || requirement.RelationshipLabel == assetCharacterMemoryLogSaveData.Data.RelationshipLabelGUID))
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.RelationshipLabelUnlocked && (requirement.RelationshipLabel == 0L || requirement.RelationshipLabel == assetCharacterMemoryLogSaveData.Data.RelationshipLabelGUID))
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return $"[Any] relationship label unlocked {requirement.Rule} {requirement.Value} times in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return $"[Null] relationship label unlocked {requirement.Rule} {requirement.Value} times in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
		}
		return $"[{labelByGUID.DisplayName}] relationship label unlocked {requirement.Rule} {requirement.Value} times in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
	}
}
