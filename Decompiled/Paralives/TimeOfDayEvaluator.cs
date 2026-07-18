using UnityEngine;

public class TimeOfDayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = Mathf.FloorToInt(ParaTime.MinutesOfDay);
		if (requirement.TimeOfDayMinimum > requirement.TimeOfDayMaximum)
		{
			if (!((float)num >= requirement.TimeOfDayMinimum))
			{
				return (float)num < requirement.TimeOfDayMaximum;
			}
			return true;
		}
		if ((float)num >= requirement.TimeOfDayMinimum)
		{
			return (float)num < requirement.TimeOfDayMaximum;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Time of day between " + FormatService.GetTimeOfDay(requirement.TimeOfDayMinimum, hour24Mode: false) + " and " + FormatService.GetTimeOfDay(requirement.TimeOfDayMaximum, hour24Mode: false);
	}
}
