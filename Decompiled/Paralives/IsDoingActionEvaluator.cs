using Setting;

public class IsDoingActionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		AssetCharacterData data2 = character.Data;
		if (data2.CurrentOccupationIndex != -1)
		{
			return false;
		}
		for (int num = data2.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = data2.MemoryLogSaveData[num];
			if ((!requirement.TargettingSpecificItemSkin || requirement.ItemSkin == assetCharacterMemoryLogSaveData.Data.ItemSkinGUID) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.EndTime >= ParaTime.LastTotalMinutes)
			{
				return assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RecentAction == 0L)
		{
			return "Is doing action [...]";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return "Is doing action [NULL]";
		}
		return "Is doing action " + actionByGUID.DisplayName;
	}
}
