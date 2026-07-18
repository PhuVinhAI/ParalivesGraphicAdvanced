using Setting;

public class AudioEffectRestrictionSetter : SetterAdHoc
{
	public AudioEffectRestrictionSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetValueType(AudioVariableTypes valueType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ValueType", typeof(AudioVariableTypes), -1, 0uL));
		Setter.SetFieldValue(valueType);
	}

	public void SetMinimumValueDifferenceAllowed(float minimumValueDifferenceAllowed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumValueDifferenceAllowed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minimumValueDifferenceAllowed);
	}
}
