using Setting;

public class RequestVacationMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "When the Para requests a vacation day";
	}
}
