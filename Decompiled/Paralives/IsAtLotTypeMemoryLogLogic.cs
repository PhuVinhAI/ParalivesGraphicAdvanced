using System.Collections.Generic;
using Setting;
using UnityEngine;

public class IsAtLotTypeMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.LotTypeGUID == newMemory.LotTypeGUID;
	}

	public override bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		return true;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.LotTypeGUID != 0L && data.LotTypeGUID != trigger.LotTypeGUID)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		string item = (usesStartTime ? "UIMemories_IsAtLotType_Start" : "UIMemories_IsAtLotType_End");
		List<string> list = new List<string>();
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(memory.Data.LotTypeGUID);
		list.Add((lotTypeByGUID == null) ? GetUnknownSubject() : lotTypeByGUID.DisplayName);
		return (item, list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(trigger.LotTypeGUID);
		if (lotTypeByGUID != null)
		{
			text = lotTypeByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " is at lot type " + text;
	}
}
