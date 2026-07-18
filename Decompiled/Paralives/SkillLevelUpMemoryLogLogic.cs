using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SkillLevelUpMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.SkillGUID == newMemory.SkillGUID)
		{
			return oldMemory.Value == newMemory.Value;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.SkillGUID != 0L && data.SkillGUID != trigger.SkillGUID)
		{
			return false;
		}
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(memory.Data.SkillGUID);
		list.Add((skillByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("SkillName_" + skillByGUID.DisplayName));
		list.Add(memory.Data.Value.ToString());
		return ("UIMemories_SkillLevelUp", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "(any skill)";
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(trigger.SkillGUID);
		if (skillByGUID != null)
		{
			text = skillByGUID.DisplayName;
		}
		return "Skill " + text + " has leveled up";
	}
}
