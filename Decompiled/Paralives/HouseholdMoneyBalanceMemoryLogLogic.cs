using System.Collections.Generic;
using Setting;
using UnityEngine;

public class HouseholdMoneyBalanceMemoryLogLogic : MemoryLogLogic
{
	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return true;
	}

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.Value == newMemory.Value;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		list.Add(memory.Data.Value.ToString());
		return ("UIMemories_HouseholdMoneyBalance", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Household money balance " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
