using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EmotionMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.EmotionGUID == newMemory.EmotionGUID)
		{
			return oldMemory.Value == newMemory.Value;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.EmotionGUID != 0L)
		{
			return data.EmotionGUID == trigger.EmotionGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Sprite item = null;
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(memory.Data.EmotionGUID);
		list.Add((emotionByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("Emotion_" + emotionByGUID.DisplayName));
		list.Add(memory.Data.Value.ToString() ?? "");
		if (emotionByGUID != null)
		{
			item = AssetManager.Instance.GetSprite(emotionByGUID.Icon);
		}
		return ("UIMemories_Emotion", list, item);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(trigger.EmotionGUID);
		if (emotionByGUID != null)
		{
			text = emotionByGUID.DisplayName;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileInRange || trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileNotInRange)
		{
			return "Emotion " + text + " " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.ValueRangeStart + " to " + trigger.ValueRangeEnd;
		}
		return "Emotion " + text + " " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
