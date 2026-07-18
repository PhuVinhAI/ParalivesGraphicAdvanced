using System.Collections.Generic;
using Setting;
using UnityEngine;

public class QuitOccupationMemoryLogLogic : MemoryLogLogic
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
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		string item = (memory.WasCancelled ? "UIMemories_WasFired" : "UIMemories_QuitOccupation");
		List<string> list = new List<string>();
		Sprite item2 = null;
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(memory.Data.OccupationGUID);
		list.Add((occupationByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("OccupationName_" + occupationByGUID.DisplayName));
		if (occupationByGUID != null)
		{
			Sprite sprite = AssetManager.Instance.GetSprite(Settings.Get<Occupations>().IconSchool);
			Sprite sprite2 = AssetManager.Instance.GetSprite(Settings.Get<Occupations>().IconWork);
			item2 = ((occupationByGUID.Type == SchoolJobTypes.School) ? sprite : sprite2);
		}
		return (item, list, item2);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "(any)";
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(trigger.OccupationGUID);
		if (occupationByGUID != null)
		{
			text = occupationByGUID.DisplayName;
		}
		return "Quit occupation " + text;
	}
}
