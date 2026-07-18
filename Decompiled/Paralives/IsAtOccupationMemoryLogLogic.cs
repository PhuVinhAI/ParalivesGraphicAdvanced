using System.Collections.Generic;
using Setting;
using UnityEngine;

public class IsAtOccupationMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.OccupationGUID == newMemory.OccupationGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.OccupationGUID != 0L && data.OccupationGUID != trigger.OccupationGUID)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		string item = "";
		List<string> list = new List<string>();
		Sprite item2 = null;
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByGUID = occupations.GetOccupationByGUID(memory.Data.OccupationGUID);
		if (occupationByGUID != null)
		{
			item = ((occupationByGUID.Type != SchoolJobTypes.Job) ? (usesStartTime ? "UIMemories_IsAtOccupation_School_Start" : "UIMemories_IsAtOccupation_School_End") : (usesStartTime ? "UIMemories_IsAtOccupation_Work_Start" : "UIMemories_IsAtOccupation_Work_End"));
			list.Add(TranslationManager.Get("OccupationName_" + occupationByGUID.DisplayName));
			Sprite sprite = AssetManager.Instance.GetSprite(occupations.IconSchool);
			Sprite sprite2 = AssetManager.Instance.GetSprite(occupations.IconWork);
			item2 = ((occupationByGUID.Type == SchoolJobTypes.School) ? sprite : sprite2);
		}
		else
		{
			list.Add(memory.MemoryLogType.ToString());
		}
		return (item, list, item2);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(trigger.OccupationGUID);
		if (occupationByGUID != null)
		{
			text = occupationByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " is at occupation " + text;
	}
}
