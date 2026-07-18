using Setting;
using UnityEngine;

public class CharacterHasUsedTogetherCardSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float b = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < Mathf.Min(data.TimeSince, b))
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == data.CharacterGUID && (!requirement.TogetherCardMustSucceed || assetCharacterMemoryLogSaveData.Data.TogetherCardIsSuccess))
			{
				TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				if (cardByGUID != null && ((assetCharacterMemoryLogSaveData.Data.TogetherCardGUID != 0L && assetCharacterMemoryLogSaveData.Data.TogetherCardGUID == requirement.TogetherCard) || (requirement.TogetherCardCategory != 0L && cardByGUID.Category == requirement.TogetherCardCategory)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		bool num = Evaluate(requirement, data);
		return (evaluatesTrue: num, progress: num ? 1f : 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = (requirement.TogetherCardMustSucceed ? "must succeed" : "");
		if (requirement.TogetherCard == 0L && requirement.TogetherCardCategory == 0L)
		{
			return "Character has used card [not set] in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
		TogetherCardCategory categoryByGUID = Settings.Get<Together>().GetCategoryByGUID(requirement.TogetherCardCategory);
		if (cardByGUID == null && categoryByGUID == null)
		{
			return "Character has used card [null] in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		string text2 = ((cardByGUID != null) ? cardByGUID.DisplayName : ("of type " + categoryByGUID.DisplayName));
		return "Character has used card [" + text2 + "] in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes) + " " + text;
	}
}
