using Setting;

public class OccupationStrikeMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.OccupationGUID == newMemory.OccupationGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.OccupationGUID != 0L && data.OccupationGUID != trigger.OccupationGUID)
		{
			return false;
		}
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "(any)";
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(trigger.OccupationGUID);
		if (occupationByGUID != null)
		{
			text = occupationByGUID.DisplayName;
		}
		return "Got a strike at occupation " + text;
	}
}
