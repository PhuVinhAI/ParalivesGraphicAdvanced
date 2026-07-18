using Setting;

public class WantFailedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.WantGUID != 0L && data.WantGUID != trigger.WantGUID)
		{
			return false;
		}
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "(any want)";
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(trigger.WantGUID);
		if (wantByGUID != null)
		{
			text = wantByGUID.DisplayName;
		}
		return " Want " + text + " failed";
	}
}
