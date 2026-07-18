using Setting;

public class CharacterHasUsedTogetherCardInGroupeSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && assetCharacterMemoryLogSaveData.Data.SocialGroupGUID == data.SocialGroupGUID && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID && assetCharacterMemoryLogSaveData.StartTime > num && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard)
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
			return "Character has used card [not set] in the group in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		if (cardByGUID == null)
		{
			return "Character has used card [null] in the group in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "Character has used card [" + cardByGUID.DisplayName + "] in the group in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
