using Setting;

public class AlwaysMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Always";
	}
}
