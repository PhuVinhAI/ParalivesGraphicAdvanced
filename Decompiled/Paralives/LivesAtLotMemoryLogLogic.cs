using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LivesAtLotMemoryLogLogic : MemoryLogLogic
{
	public override bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		return true;
	}

	public override void Refresh(AssetCharacterMemoryLogSaveData memory)
	{
		memory.Data.Value = memory.EndTime - memory.StartTime;
		base.Refresh(memory);
	}

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.LotGUID == newMemory.LotGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return true;
	}

	public override bool IsValueTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		MemoryLogValueTrigger memoryLogTimeTrigger = trigger.MemoryLogTimeTrigger;
		float value = data.Value;
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.Is && value != trigger.TimeValue)
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.OnBecomeHigherThan && value <= trigger.TimeValue)
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.OnBecomeLowerThan && value >= trigger.TimeValue)
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.WhileInRange && (value < trigger.TimeValueRangeStart || value > trigger.TimeValueRangeEnd))
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.WhileNotInRange && (value >= trigger.TimeValueRangeStart || value <= trigger.TimeValueRangeEnd))
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.WhileHigherOrEqual && value < trigger.TimeValue)
		{
			return false;
		}
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.WhileLowerOrEqual && value > trigger.TimeValue)
		{
			return false;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		return ("UIMemories_LivesAtLot", new List<string>
		{
			memory.Data.LotGUID.ToString(),
			memory.Data.Value.ToString()
		}, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		MemoryLogValueTrigger memoryLogTimeTrigger = trigger.MemoryLogTimeTrigger;
		if (memoryLogTimeTrigger == MemoryLogValueTrigger.WhileInRange || memoryLogTimeTrigger == MemoryLogValueTrigger.WhileNotInRange)
		{
			return "Has been living at the same lot " + trigger.MemoryLogTimeTrigger.ToString() + " " + FormatService.GetTimeOfDay(trigger.TimeValueRangeStart, hour24Mode: true) + " to " + FormatService.GetTimeOfDay(trigger.TimeValueRangeEnd, hour24Mode: true);
		}
		return "Has been living at the same lot " + trigger.MemoryLogTimeTrigger.ToString() + " " + FormatService.GetTimeOfDay(trigger.TimeValue, hour24Mode: true);
	}
}
