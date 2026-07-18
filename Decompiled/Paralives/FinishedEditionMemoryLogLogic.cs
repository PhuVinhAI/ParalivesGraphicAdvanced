using Setting;

public class FinishedEditionMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return logTrigger == MemoryLogTrigger.OnStart;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "When the Para is done being edited in the PAM";
	}
}
