using Setting;

public class LotValueMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.Value == newMemory.Value;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Lot value " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
