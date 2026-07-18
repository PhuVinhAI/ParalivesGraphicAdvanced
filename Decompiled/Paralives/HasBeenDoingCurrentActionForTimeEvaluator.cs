using Setting;

public class HasBeenDoingCurrentActionForTimeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			CurrentAction currentAction = item.CurrentActionList[item.CurrentActionListIndex];
			for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.Data.ActionGUID == currentAction.ActionSettingGUID && !assetCharacterMemoryLogSaveData.WasCancelled)
				{
					if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - requirement.MinutesValue)
					{
						break;
					}
					if (assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime >= requirement.MinutesValue)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has been doing current action for " + requirement.MinutesValue;
	}
}
