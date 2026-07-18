using Setting;

public class TimeIntervalMemoryLogLogic : MemoryLogLogic
{
	public override bool IsTimeMemory => true;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsTimeTriggerMet(BrainTrigger trigger, int lastTotalMinutes, int totalMinutes)
	{
		for (int i = lastTotalMinutes; i < totalMinutes; i++)
		{
			if ((float)i % trigger.TimeInterval == 0f)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Every " + FormatService.GetElapsedTimeFromMinutes(trigger.TimeInterval);
	}
}
