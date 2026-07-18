using Setting;

public class TogetherCardWasUsedByCharacterSinceTheGroupFormedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.SocialGroupGUID == data.SocialGroupGUID && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.TogetherCard == 0L)
		{
			return "Together card [not set] was used by character since the group formed";
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		if (cardByGUID == null)
		{
			return "Together card [null] was used by character since the group formed";
		}
		return "Together card [" + cardByGUID.DisplayName + "] was used by character since the group formed";
	}
}
