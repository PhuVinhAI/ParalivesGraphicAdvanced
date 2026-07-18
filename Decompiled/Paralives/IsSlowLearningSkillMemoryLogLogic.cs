using Setting;

public class IsSlowLearningSkillMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.SkillGUID == newMemory.SkillGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.SkillGUID != 0L && data.SkillGUID != trigger.SkillGUID)
		{
			return false;
		}
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(trigger.SkillGUID);
		if (skillByGUID != null)
		{
			text = skillByGUID.DisplayName;
		}
		return "Skill " + text + " is slowly increasing";
	}
}
