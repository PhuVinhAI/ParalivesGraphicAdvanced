using Setting;

public class TogetherCardWasUsedLastInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.SocialGroupGUID == data.SocialGroupGUID)
			{
				return assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.TogetherCard == 0L)
		{
			return "Together card [not set] was used last in group";
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		if (cardByGUID == null)
		{
			return "Together card [null] was used last in group";
		}
		return "Together card [" + cardByGUID.DisplayName + "] was used last in group";
	}
}
