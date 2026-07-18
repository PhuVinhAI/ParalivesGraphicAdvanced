using Setting;

public class ActionPerformedOnSelfByOtherCharacterNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.CharacterGUID)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}
}
