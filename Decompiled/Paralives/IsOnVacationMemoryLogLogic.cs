using Setting;

public class IsOnVacationMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.OccupationGUID == newMemory.OccupationGUID;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "When the Para is on vacation day";
	}
}
