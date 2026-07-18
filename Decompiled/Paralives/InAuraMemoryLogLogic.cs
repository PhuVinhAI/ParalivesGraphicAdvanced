using System.Collections.Generic;
using Setting;
using UnityEngine;

public class InAuraMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.AuraGUID == newMemory.AuraGUID)
		{
			return oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.AuraGUID != 0L && data.AuraGUID != trigger.AuraGUID)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(trigger.AuraGUID);
		if (auraByGUID != null)
		{
			text = auraByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " InAura " + text;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(memory.Data.AuraGUID);
		list.Add((auraByGUID == null) ? GetUnknownSubject() : auraByGUID.DisplayName);
		return ("UIMemories_InAura", list, null);
	}
}
