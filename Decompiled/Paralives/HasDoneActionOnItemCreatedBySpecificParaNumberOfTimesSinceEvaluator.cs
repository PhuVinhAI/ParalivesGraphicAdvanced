using Setting;

public class HasDoneActionOnItemCreatedBySpecificParaNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (!((assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID == 0) | (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Action)) && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				if ((requirement.IgnoringSelf && assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID == data.CharacterGUID) || data.OtherCharacterGUID != assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID)
				{
					return (evaluatesTrue: false, progress: 0f);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = (requirement.IgnoringSelf ? "by OTHER PARA" : "by SELF");
		if (requirement.RecentAction == 0L)
		{
			return "Has done action [...] with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return "Has done action [NULL] with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "Has done action " + actionByGUID.DisplayName + " with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
