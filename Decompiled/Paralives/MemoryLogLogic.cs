using System.Collections.Generic;
using Setting;
using UnityEngine;

public abstract class MemoryLogLogic
{
	public virtual bool IsValueMemory => true;

	public virtual bool IsTimeMemory => false;

	public abstract bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory);

	public virtual bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		return memory.EndTime == ParaTime.LastTotalMinutes;
	}

	public virtual void Refresh(AssetCharacterMemoryLogSaveData memory)
	{
		memory.EndTime = ParaTime.TotalMinutes;
	}

	public virtual bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return false;
	}

	public virtual bool IsValueTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		float value = data.Value;
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.Is && (logTrigger != MemoryLogTrigger.While || value != trigger.Value))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.OnBecomeHigherThan && (logTrigger != MemoryLogTrigger.OnStart || value <= trigger.Value))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.OnBecomeLowerThan && (logTrigger != MemoryLogTrigger.OnStart || value >= trigger.Value))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileInRange && (logTrigger != MemoryLogTrigger.While || value < trigger.ValueRangeStart || value > trigger.ValueRangeEnd))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileNotInRange && (logTrigger != MemoryLogTrigger.While || value >= trigger.ValueRangeStart || value <= trigger.ValueRangeEnd))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileHigherOrEqual && (logTrigger != MemoryLogTrigger.While || value < trigger.Value))
		{
			return false;
		}
		if (trigger.MemoryLogValueTrigger == MemoryLogValueTrigger.WhileLowerOrEqual && (logTrigger != MemoryLogTrigger.While || value > trigger.Value))
		{
			return false;
		}
		return true;
	}

	public virtual bool IsActionTriggerMet(BrainTrigger trigger, MemoryLogTriggerWithCancelAndComplete actionTrigger, MemoryData data)
	{
		return false;
	}

	public virtual bool IsTimeTriggerMet(BrainTrigger trigger, int lastTotalMinutes, int totalMinutes)
	{
		return false;
	}

	public virtual (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		return ("UIMemories_DefaultType", new List<string> { memory.MemoryLogType.ToString() }, null);
	}

	protected string GetUnknownSubject()
	{
		return TranslationManager.Get("UIMemories_UnknownSubject");
	}

	public virtual string GetControlPanelString(BrainTrigger trigger)
	{
		return "...";
	}
}
