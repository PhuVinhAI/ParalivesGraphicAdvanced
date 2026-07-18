using Setting;

public class RelationshipLabelUnlockedWithCharacterSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < num)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.RelationshipLabelUnlocked && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.OtherCharacterGUID && (requirement.RelationshipLabel == 0L || requirement.RelationshipLabel == assetCharacterMemoryLogSaveData.Data.RelationshipLabelGUID))
			{
				return true;
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.RelationshipLabelUnlocked)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				if (assetCharacterMemoryLogSaveData.Data.RelationshipLabelGUID == requirement.RelationshipLabel && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.OtherCharacterGUID)
				{
					return (evaluatesTrue: true, progress: 1f);
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return "[Any] relationship label unlocked with target character in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return "[Null] relationship label unlocked with target character in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "[" + labelByGUID.DisplayName + "] relationship label unlocked with target character in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
