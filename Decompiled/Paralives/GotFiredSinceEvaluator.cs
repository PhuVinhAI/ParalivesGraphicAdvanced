using Setting;

public class GotFiredSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.OccupationStrike && !(assetCharacterMemoryLogSaveData.StartTime >= num))
			{
				AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[assetCharacterMemoryLogSaveData.Data.OccupationIndex];
				int maxNumberOfStrikesToGetFired = Settings.Get<Occupations>().GetMaxNumberOfStrikesToGetFired(character, assetCharacterMemoryLogSaveData.Data.OccupationIndex);
				if (assetCharacterOccupationData.HasEndedWorkedDay && assetCharacterOccupationData.NumberOfStrikes == maxNumberOfStrikesToGetFired)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Got From Fired From Occupation";
	}
}
