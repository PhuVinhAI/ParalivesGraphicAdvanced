using Setting;

public class NeedValueHasBeenSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.Need == 0L)
		{
			return false;
		}
		foreach (AssetCharacterMemoryLogSaveData memoryLogSaveDatum in CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID).Data.MemoryLogSaveData)
		{
			if (memoryLogSaveDatum.MemoryLogType == MemoryLogType.Need && memoryLogSaveDatum.Data.NeedGUID == requirement.Need && ParaTime.TotalMinutes - memoryLogSaveDatum.EndTime <= requirement.TimePeriodSinceInMinutes && ComparaisonService.Compare(requirement.Rule, memoryLogSaveDatum.Data.Value, requirement.Value))
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return $"Need [Not Set] {requirement.Rule} {requirement.Value} in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return $"Need [Null] {requirement.Rule} {requirement.Value} in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
		}
		return $"Need {needByGUID.DisplayName} {requirement.Rule} {requirement.Value} in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
	}
}
