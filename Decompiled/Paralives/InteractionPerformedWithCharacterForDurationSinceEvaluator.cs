using Setting;

public class InteractionPerformedWithCharacterForDurationSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Interaction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Interaction && (requirement.LotType == 0L || requirement.LotType == assetCharacterMemoryLogSaveData.Data.LotTypeGUID) && assetCharacterMemoryLogSaveData.Data.InteractionGUID == requirement.Interaction && data.OtherCharacterGUID == assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
			}
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(requirement.Value);
		if (requirement.Interaction == 0L)
		{
			return $"[INTERACTION] performed with character for {requirement.Rule} {elapsedTimeFromMinutes}";
		}
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(requirement.Interaction);
		if (interactionByGUID == null)
		{
			return $"Is doing interaction [NULL] with character for {requirement.Rule} {elapsedTimeFromMinutes}";
		}
		return $"Is doing interaction {interactionByGUID.DisplayName} with character for {requirement.Rule} {elapsedTimeFromMinutes}";
	}
}
