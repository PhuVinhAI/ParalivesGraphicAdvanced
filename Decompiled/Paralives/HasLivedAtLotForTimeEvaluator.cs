using Setting;

public class HasLivedAtLotForTimeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LivesAtLot)
			{
				return ComparaisonService.Compare(requirement.Rule, assetCharacterMemoryLogSaveData.Data.Value, requirement.MinutesValue);
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has lived at lot for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
