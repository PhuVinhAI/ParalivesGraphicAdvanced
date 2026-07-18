using Setting;

public class UseTogetherCardInCategoryDuringActionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.SocialGroupGUID == data.SocialGroupGUID)
			{
				TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				if (cardByGUID != null && cardByGUID.Category == requirement.TogetherCardCategory)
				{
					AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[0];
					if (assetCharacterDataInteraction.CurrentActionList == null || assetCharacterDataInteraction.CurrentActionList.Count <= assetCharacterDataInteraction.CurrentActionListIndex)
					{
						return false;
					}
					if (assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].ActionSettingGUID == requirement.RecentAction)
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
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		TogetherCardCategory categoryByGUID = Settings.Get<Together>().GetCategoryByGUID(requirement.TogetherCardCategory);
		string text = ((actionByGUID != null) ? (actionByGUID.DisplayName ?? "") : "[ACTION]");
		string text2 = ((categoryByGUID != null) ? (categoryByGUID.DisplayName ?? "") : "[CATEGORY]");
		return "Use a together card of category " + text2 + " during " + text;
	}
}
