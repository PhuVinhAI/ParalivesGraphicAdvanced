using Setting;

public class IsInAuraForTimeSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.InAura && assetCharacterMemoryLogSaveData.Data.AuraGUID == requirement.Aura)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				if (!requirement.CheckInside)
				{
					num = ParaTime.LastTotalMinutes - assetCharacterMemoryLogSaveData.EndTime;
					break;
				}
				num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
				if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
				{
					break;
				}
			}
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "...";
		if (requirement.Aura != 0L)
		{
			Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(requirement.Aura);
			arg = ((auraByGUID != null) ? auraByGUID.DisplayName : "Null");
		}
		if (requirement.CheckInside)
		{
			return $"Has Been Inside Aura [{arg}] for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
		}
		return $"Has Been Outside Aura [{arg}] for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
	}
}
