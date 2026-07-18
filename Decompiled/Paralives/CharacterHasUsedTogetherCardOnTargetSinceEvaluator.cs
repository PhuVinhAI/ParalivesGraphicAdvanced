using Setting;

public class CharacterHasUsedTogetherCardOnTargetSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (!(assetCharacterMemoryLogSaveData.StartTime < data.TimeSince) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && (!requirement.TogetherCardMustSucceed || assetCharacterMemoryLogSaveData.Data.TogetherCardIsSuccess) && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID && assetCharacterMemoryLogSaveData.Data.TogetherCardTargetGUID == data.OtherCharacterGUID)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID2 == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		for (int num2 = characterByGUID2.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData2 = characterByGUID2.Data.MemoryLogSaveData[num2];
			if (!(assetCharacterMemoryLogSaveData2.StartTime < data.TimeSince) && assetCharacterMemoryLogSaveData2.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData2.WasCancelled && (!requirement.TogetherCardMustSucceed || assetCharacterMemoryLogSaveData2.Data.TogetherCardIsSuccess) && assetCharacterMemoryLogSaveData2.Data.TogetherCardGUID == requirement.TogetherCard && assetCharacterMemoryLogSaveData2.Data.TogetherCardUserGUID == data.CharacterGUID)
			{
				assetCharacterMemoryLogSaveData2.FlagTime = ParaTime.TotalMinutes;
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.TogetherCard == 0L)
		{
			return "Character has used card [not set] on target want character";
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		if (cardByGUID == null)
		{
			return "Character has used card [null] on target want character";
		}
		return "Character has used card [" + cardByGUID.DisplayName + "] on target want character";
	}
}
