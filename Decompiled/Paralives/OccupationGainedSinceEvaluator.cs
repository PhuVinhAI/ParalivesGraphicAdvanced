using Setting;

public class OccupationGainedSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.GainedOccupation && assetCharacterMemoryLogSaveData.StartTime >= num)
			{
				return true;
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Occupation))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.GainedOccupation && (requirement.Occupation == 0L || assetCharacterMemoryLogSaveData.Data.OccupationGUID == requirement.Occupation))
			{
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(requirement.Occupation);
		string text = ((occupationByGUID != null) ? occupationByGUID.DisplayName : "[NULL]");
		if (requirement.Occupation == 0L)
		{
			return "Gained any new occupation since";
		}
		return "Gained " + text + " occupation";
	}
}
