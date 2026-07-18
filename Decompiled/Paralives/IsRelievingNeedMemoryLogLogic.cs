using Setting;

public class IsRelievingNeedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.NeedGUID == newMemory.NeedGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.NeedGUID != 0L)
		{
			return data.NeedGUID == trigger.NeedGUID;
		}
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(trigger.NeedGUID);
		if (needByGUID != null)
		{
			text = needByGUID.DisplayName;
		}
		return "Need " + text + " is relieving";
	}
}
