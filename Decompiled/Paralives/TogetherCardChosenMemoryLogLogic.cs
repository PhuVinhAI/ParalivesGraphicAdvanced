using System.Collections.Generic;
using Setting;
using UnityEngine;

public class TogetherCardChosenMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.TogetherCardGUID != 0L)
		{
			return data.TogetherCardGUID == trigger.TogetherCardGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(memory.Data.TogetherCardGUID);
		list.Add((cardByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("TogetherCard_" + cardByGUID.DisplayName));
		AssetCharacter character = AssetManager.Instance.GetCharacter(memory.Data.OtherCharacterGUID);
		list.Add((character == null) ? GetUnknownSubject() : character.Data.FullName);
		return ("UIMemories_TogetherCardChosen", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(trigger.TogetherCardGUID);
		if (cardByGUID != null)
		{
			text = cardByGUID.DisplayName;
		}
		return "Together card selected " + text;
	}
}
