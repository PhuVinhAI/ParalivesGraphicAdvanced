using Setting;

public class HasAnyActiveOccupationMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.OccupationIndex == newMemory.OccupationIndex;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Has any active occupation ";
	}
}
