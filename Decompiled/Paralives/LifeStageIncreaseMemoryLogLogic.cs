using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LifeStageIncreaseMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.LifeStageGUID == newMemory.LifeStageGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.LifeStageGUID != 0L)
		{
			return data.LifeStageGUID == trigger.LifeStageGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		LifeStage lifeStageByGUID = Settings.Get<LifeStages>().GetLifeStageByGUID(memory.Data.LifeStageGUID);
		list.Add((lifeStageByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("LifeStage_" + lifeStageByGUID.DisplayName, 0uL));
		return ("UIMemories_LifestageIncrease", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Life Stage increase";
	}
}
