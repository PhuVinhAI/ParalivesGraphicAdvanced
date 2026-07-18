using Setting;

public class HasBeenBackFromOccupationForDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		float value = 0f;
		bool flag = false;
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsAtOccupation)
			{
				value = ParaTime.TotalMinutes - assetCharacterMemoryLogSaveData.EndTime;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, value, requirement.TimePeriodSinceInMinutes);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has been back from occupation for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
	}
}
