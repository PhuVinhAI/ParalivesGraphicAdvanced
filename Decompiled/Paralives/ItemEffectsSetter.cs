using Setting;

public class ItemEffectsSetter : SetterAdHoc
{
	public ItemEffectsSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetDuration(float duration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Duration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(duration);
	}

	public void SetInstant(bool instant)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Instant", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(instant);
	}

	public void SetState(ulong state)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("State", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(state);
	}

	public void SetStateEffect(StateRuleEffect stateEffect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StateEffect", typeof(StateRuleEffect), -1, 0uL));
		Setter.SetFieldValue(stateEffect);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
