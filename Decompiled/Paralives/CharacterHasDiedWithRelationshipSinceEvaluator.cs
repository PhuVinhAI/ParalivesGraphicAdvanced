using Setting;

public class CharacterHasDiedWithRelationshipSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			bool flag = false;
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel && !((float)relationshipLabelDatum.Level < requirement.Value))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(relationship.With);
			if (!characterByGUID.Data.IsDead)
			{
				continue;
			}
			for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
				if (!(assetCharacterMemoryLogSaveData.StartTime < num) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Died)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetCharacterRelationshipData relationship in _assetManager.GetCharacter(data.CharacterGUID).Data.Relationships)
		{
			bool flag = false;
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel && !((float)relationshipLabelDatum.Level < requirement.Value))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(relationship.With);
			if (!characterByGUID.Data.IsDead)
			{
				continue;
			}
			for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
				if (!(assetCharacterMemoryLogSaveData.StartTime < data.TimeSince) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Died)
				{
					return (evaluatesTrue: true, progress: 1f);
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
