using Setting;

public class WantFailedSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.WantFailed && !assetCharacterMemoryLogSaveData.WasCancelled && !(assetCharacterMemoryLogSaveData.EndTime < num) && (assetCharacterMemoryLogSaveData.Data.WantGUID == requirement.Want || requirement.Want == 0L))
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "Any Want";
		if (requirement.Want != 0L)
		{
			text = "null";
			Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(requirement.Want);
			if (wantByGUID != null)
			{
				text = wantByGUID.DisplayName;
			}
		}
		return "[" + text + "] failed in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
