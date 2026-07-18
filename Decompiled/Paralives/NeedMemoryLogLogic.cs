using System.Collections.Generic;
using Setting;
using UnityEngine;

public class NeedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.NeedGUID == newMemory.NeedGUID)
		{
			return oldMemory.Value == newMemory.Value;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.NeedGUID != 0L)
		{
			return data.NeedGUID == trigger.NeedGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Sprite item = null;
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(memory.Data.NeedGUID);
		list.Add((needByGUID == null) ? GetUnknownSubject() : needByGUID.TranslationKey);
		list.Add(memory.Data.Value.ToString() ?? "");
		if (needByGUID != null)
		{
			item = AssetManager.Instance.GetSprite(needByGUID.Icon);
		}
		return ("UIMemories_Need", list, item);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(trigger.NeedGUID);
		if (needByGUID != null)
		{
			text = needByGUID.DisplayName;
		}
		return "Need " + text + " " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
