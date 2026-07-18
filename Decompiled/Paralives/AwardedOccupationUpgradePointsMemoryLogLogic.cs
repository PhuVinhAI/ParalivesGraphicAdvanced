using Setting;

public class AwardedOccupationUpgradePointsMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Awarded occupation upgrade points " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
