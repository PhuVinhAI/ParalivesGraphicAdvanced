using System.Collections.Generic;
using Setting;
using UnityEngine;

public class HasStatusEffectMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.StatusEffectGUID == newMemory.StatusEffectGUID)
		{
			return oldMemory.BrainLogicGUID == newMemory.BrainLogicGUID;
		}
		return false;
	}

	public override bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		if (memory.EndTime != ParaTime.LastTotalMinutes)
		{
			return memory.EndTime == ParaTime.TotalMinutes;
		}
		return true;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.StatusEffectGUID != 0L && data.StatusEffectGUID != trigger.StatusEffectGUID)
		{
			return false;
		}
		if (trigger.BrainLogicThatGaveStatusEffectGUID != 0L && data.BrainLogicGUID != trigger.BrainLogicThatGaveStatusEffectGUID)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		string item = (usesStartTime ? "UIMemories_HasStatusEffect_Start" : "UIMemories_HasStatusEffect_End");
		List<string> list = new List<string>();
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(memory.Data.StatusEffectGUID);
		list.Add((statusEffectByGUID == null) ? GetUnknownSubject() : statusEffectByGUID.DisplayName);
		return (item, list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(trigger.StatusEffectGUID);
		if (statusEffectByGUID != null)
		{
			text = statusEffectByGUID.DisplayName;
		}
		if (trigger.BrainLogicThatGaveStatusEffectGUID == 0L)
		{
			return trigger.MemoryLogTrigger.ToString() + " has status effect " + text;
		}
		string text2 = "...";
		BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(trigger.BrainLogicThatGaveStatusEffectGUID);
		if (brainTriggerAndLogicByGUID != null)
		{
			text2 = brainTriggerAndLogicByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " has status effect " + text + " given specifically by trigger " + text2;
	}
}
