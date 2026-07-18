using Setting;

public class NeedWasFullSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.Need == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		foreach (AssetCharacterMemoryLogSaveData memoryLogSaveDatum in characterByGUID.Data.MemoryLogSaveData)
		{
			if (memoryLogSaveDatum.MemoryLogType == MemoryLogType.Need && memoryLogSaveDatum.Data.NeedGUID == requirement.Need && ParaTime.TotalMinutes - memoryLogSaveDatum.EndTime <= requirement.TimePeriodSinceInMinutes)
			{
				return memoryLogSaveDatum.Data.Value == _needManager.GetNeedCap(requirement.Need, characterByGUID);
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return "Need [Not Set] was full in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Need [Null] was full in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "Need " + needByGUID.DisplayName + " was full in the last  " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
