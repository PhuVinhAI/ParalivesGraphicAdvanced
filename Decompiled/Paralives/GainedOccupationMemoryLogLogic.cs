using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainedOccupationMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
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
		List<string> list = new List<string>();
		Sprite item = null;
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(memory.Data.OccupationGUID);
		list.Add((occupationByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("OccupationName_" + occupationByGUID.DisplayName));
		if (occupationByGUID != null)
		{
			Sprite sprite = AssetManager.Instance.GetSprite(Settings.Get<Occupations>().IconSchool);
			Sprite sprite2 = AssetManager.Instance.GetSprite(Settings.Get<Occupations>().IconWork);
			item = ((occupationByGUID.Type == SchoolJobTypes.School) ? sprite : sprite2);
		}
		return ("UIMemories_GainedOccupation", list, item);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(trigger.OccupationGUID);
		if (occupationByGUID != null)
		{
			text = occupationByGUID.DisplayName;
		}
		return "Gained occupation " + text;
	}
}
