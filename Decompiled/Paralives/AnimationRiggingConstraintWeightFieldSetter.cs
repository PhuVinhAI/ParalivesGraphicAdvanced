using Setting;

public class AnimationRiggingConstraintWeightFieldSetter : SetterAdHoc
{
	public AnimationRiggingConstraintWeightFieldSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetConstraintName(string constraintName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(constraintName);
	}

	public void SetField(AnimationRiggingConstraintsWeightFields field)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Field", typeof(AnimationRiggingConstraintsWeightFields), -1, 0uL));
		Setter.SetFieldValue(field);
	}
}
