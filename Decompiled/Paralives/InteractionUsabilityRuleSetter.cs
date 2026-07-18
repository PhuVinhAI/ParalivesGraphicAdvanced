using Setting;

public class InteractionUsabilityRuleSetter : SetterAdHoc
{
	public ContextRequirementSetter Requirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public InteractionUsabilityRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayRule(HowToDisplayIfNotMet displayRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayRule", typeof(HowToDisplayIfNotMet), -1, 0uL));
		Setter.SetFieldValue(displayRule);
	}

	public void SetGreyedOutTooltip(string greyedOutTooltip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GreyedOutTooltip", typeof(string), -1, 0uL));
		Setter.SetFieldValue(greyedOutTooltip);
	}

	public void SetShowCostFromRequirements(bool showCostFromRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowCostFromRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showCostFromRequirements);
	}

	public void SetShowCooldownFromRequirements(bool showCooldownFromRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowCooldownFromRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showCooldownFromRequirements);
	}
}
