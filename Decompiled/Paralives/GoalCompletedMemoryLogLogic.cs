using Setting;

public class GoalCompletedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.GoalGUID == newMemory.GoalGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.GoalGUID != 0L && data.GoalGUID != trigger.GoalGUID)
		{
			return false;
		}
		return logTrigger == MemoryLogTrigger.OnEnd;
	}
}
