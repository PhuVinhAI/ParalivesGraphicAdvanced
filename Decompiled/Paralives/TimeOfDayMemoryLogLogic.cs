using Setting;

public class TimeOfDayMemoryLogLogic : MemoryLogLogic
{
	public override bool IsTimeMemory => true;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsTimeTriggerMet(BrainTrigger trigger, int lastTotalMinutes, int totalMinutes)
	{
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.Is && (float)totalMinutes != trigger.TimeValue)
		{
			return false;
		}
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.OnBecomeHigherThan && (((float)lastTotalMinutes >= trigger.TimeValue && ParaTime.Day == ParaTime.LastDay) || (float)totalMinutes < trigger.TimeValue))
		{
			return false;
		}
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.WhileInRange && ((float)lastTotalMinutes < trigger.TimeValueRangeStart || (float)totalMinutes > trigger.TimeValueRangeEnd))
		{
			return false;
		}
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.WhileNotInRange && ((float)lastTotalMinutes >= trigger.TimeValueRangeStart || (float)totalMinutes <= trigger.TimeValueRangeEnd))
		{
			return false;
		}
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.WhileHigherOrEqual && (float)totalMinutes < trigger.TimeValue)
		{
			return false;
		}
		if (trigger.MemoryLogTimeTrigger == MemoryLogValueTrigger.WhileLowerOrEqual && (float)totalMinutes > trigger.TimeValue)
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		if (trigger.MemoryLogTimeTrigger != MemoryLogValueTrigger.WhileInRange && trigger.MemoryLogTimeTrigger != MemoryLogValueTrigger.WhileNotInRange)
		{
			return "Time of day " + trigger.MemoryLogTimeTrigger.ToString() + " " + FormatService.GetTimeOfDay(trigger.TimeValue, hour24Mode: true);
		}
		return "Time of day " + trigger.MemoryLogTimeTrigger.ToString() + " " + FormatService.GetTimeOfDay(trigger.TimeValueRangeStart, hour24Mode: true) + " to " + FormatService.GetTimeOfDay(trigger.TimeValueRangeEnd, hour24Mode: true);
	}
}
