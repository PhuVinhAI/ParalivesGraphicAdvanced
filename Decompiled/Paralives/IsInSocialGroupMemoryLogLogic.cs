using System.Collections.Generic;
using Setting;
using UnityEngine;

public class IsInSocialGroupMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.SocialGroupGUID == newMemory.SocialGroupGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memoryData, bool usesStartTime)
	{
		return (usesStartTime ? "UIMemories_IsInSocialGroup_Start" : "UIMemories_IsInSocialGroup_End", new List<string>(), null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return trigger.MemoryLogTrigger.ToString() + " is in social group";
	}
}
