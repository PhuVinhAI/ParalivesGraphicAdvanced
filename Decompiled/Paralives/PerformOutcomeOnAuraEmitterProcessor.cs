using Setting;

public class PerformOutcomeOnAuraEmitterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerform == null)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null || characterByGUID.Data == null || characterByGUID.Data.MemoryLogSaveData == null)
		{
			return _errorResult;
		}
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.EndTime == ParaTime.TotalMinutes && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.InAura && (outcome.Aura == 0L || assetCharacterMemoryLogSaveData.Data.AuraGUID == outcome.Aura))
			{
				data.CharacterGUID = assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID;
				Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
				foreach (Outcome outcome2 in outcomesToPerform)
				{
					OutcomeManager.Instance.ProcessOutcome(outcome2, data);
				}
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "[Any Aura]";
		if (outcome.Aura != 0L)
		{
			text = "[NULL]";
			Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(outcome.Aura);
			if (auraByGUID != null)
			{
				text = auraByGUID.DisplayName;
			}
		}
		return "Perform outcomes on any characters emitting " + text + " this character is in";
	}
}
