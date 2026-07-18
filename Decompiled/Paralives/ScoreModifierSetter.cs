public class ScoreModifierSetter : SetterAdHoc
{
	public ContextRequirementSetter ContextRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ScoreModifierSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetModifier(int modifier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Modifier", typeof(int), -1, 0uL));
		Setter.SetFieldValue(modifier);
	}

	public void SetIsMultipliedByContextRequirementValue(bool isMultipliedByContextRequirementValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsMultipliedByContextRequirementValue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isMultipliedByContextRequirementValue);
	}
}
