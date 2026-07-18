using Setting;

public class HasOccupationUnlockableMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.OccupationIndex == newMemory.OccupationIndex)
		{
			return oldMemory.OccupationUnlockableGUID == newMemory.OccupationUnlockableGUID;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.OccupationUnlockableGUID != 0L && data.OccupationUnlockableGUID != trigger.OccupationUnlockableGUID)
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(trigger.OccupationUnlockableGUID);
		string text = ((occupationUnlockableByGUID == null) ? "[not found]" : occupationUnlockableByGUID.DisplayName);
		return "Has occupation unlockable " + text;
	}
}
