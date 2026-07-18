using System.Collections.Generic;
using Setting;
using UnityEngine;

public class IsInsideMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		return true;
	}

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.IsTrue == newMemory.IsTrue;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.CheckInside != data.IsTrue)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		string item = (memory.Data.IsTrue ? "Is Inside" : "Is Outside");
		List<string> item2 = new List<string>();
		return (item, item2, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return trigger.MemoryLogTrigger.ToString() + (trigger.CheckInside ? " Is Inside" : " Is Outside");
	}
}
