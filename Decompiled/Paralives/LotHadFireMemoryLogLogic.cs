using Setting;

public class LotHadFireMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.LotGUID == newMemory.LotGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return logTrigger == trigger.MemoryLogTrigger;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return trigger.MemoryLogTrigger.ToString() + " lot is on fire";
	}
}
