using Setting;

public class RelationshipLabelLeveledWithCharacterWithRelationshipLabelSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.RelationshipLabelLeveled && (requirement.RelationshipLabel == 0L || requirement.RelationshipLabel == assetCharacterMemoryLogSaveData.Data.RelationshipLabelGUID) && RelationshipManager.Instance.IsRelationshipLabelPresent(data.CharacterGUID, assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID, requirement.WithRelationshipLabel, requirement.RelationshipLabelUseEquivalences))
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				if (requirement.CheckLevelValue)
				{
					float item = (float)RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID, requirement.WithRelationshipLabel, requirement.RelationshipLabelUseEquivalences).Level / requirement.Value;
					return (evaluatesTrue: true, progress: item);
				}
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
