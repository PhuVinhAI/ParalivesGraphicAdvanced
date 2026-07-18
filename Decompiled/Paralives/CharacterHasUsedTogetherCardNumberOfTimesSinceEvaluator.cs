using Setting;

public class CharacterHasUsedTogetherCardNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		int num2 = 0;
		for (int num3 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.StartTime < num)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID && (!requirement.TogetherCardMustSucceed || assetCharacterMemoryLogSaveData.Data.TogetherCardIsSuccess))
			{
				TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				if (cardByGUID != null && ((assetCharacterMemoryLogSaveData.Data.TogetherCardGUID != 0L && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard) || (requirement.TogetherCardCategory != 0L && cardByGUID.Category == requirement.TogetherCardCategory)))
				{
					num2++;
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num2, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID && (!requirement.TogetherCardMustSucceed || assetCharacterMemoryLogSaveData.Data.TogetherCardIsSuccess))
			{
				TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				if (cardByGUID != null && ((assetCharacterMemoryLogSaveData.Data.TogetherCardGUID != 0L && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard) || (requirement.TogetherCardCategory != 0L && cardByGUID.Category == requirement.TogetherCardCategory)))
				{
					num++;
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: (float)num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = (requirement.TogetherCardMustSucceed ? ", must succeed" : "");
		if (requirement.TogetherCard == 0L && requirement.TogetherCardCategory == 0L)
		{
			return $"Character has used card [NOT SET] {requirement.Rule} {requirement.Value} {text}";
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		TogetherCardCategory categoryByGUID = Settings.Get<Together>().GetCategoryByGUID(requirement.TogetherCardCategory);
		if (cardByGUID == null && categoryByGUID == null)
		{
			return $"Character has used card [NULL] {requirement.Rule} {requirement.Value} {text}";
		}
		string text2 = ((cardByGUID != null) ? cardByGUID.DisplayName : ("of type " + categoryByGUID.DisplayName));
		return $"Character has used card {text2} {requirement.Rule} {requirement.Value} {text}";
	}
}
