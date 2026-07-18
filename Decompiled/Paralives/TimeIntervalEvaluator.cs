public class TimeIntervalEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = (int)(ParaTime.LastTotalMinutes % 1440f);
		int num2 = (int)(ParaTime.TotalMinutes % 1440f);
		for (int i = num; i < num2; i++)
		{
			if ((float)i % requirement.Interval == 0f)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Time is at an interval of " + requirement.Interval + " minutes";
	}
}
