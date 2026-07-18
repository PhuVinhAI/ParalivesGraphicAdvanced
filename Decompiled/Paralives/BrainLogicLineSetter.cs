using Setting;

public class BrainLogicLineSetter : SetterAdHoc
{
	public OutcomeSetter Outcome
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcome", typeof(Outcome), -1, 0uL));
			return new OutcomeSetter
			{
				Setter = Setter
			};
		}
	}

	public BrainLogicLineSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetLogicType(BrainLogicType logicType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LogicType", typeof(BrainLogicType), -1, 0uL));
		Setter.SetFieldValue(logicType);
	}

	public ContextRequirementSetter ContextRequirement_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirement_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirement_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetContextRequirementEvaluation(ConditionEvaluation contextRequirementEvaluation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirementEvaluation", typeof(ConditionEvaluation), -1, 0uL));
		Setter.SetFieldValue(contextRequirementEvaluation);
	}

	public void SetSeedType(PickSeedType seedType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SeedType", typeof(PickSeedType), -1, 0uL));
		Setter.SetFieldValue(seedType);
	}

	public void SetPickAmount(int pickAmount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PickAmount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(pickAmount);
	}

	public void SetIndentation(int indentation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Indentation", typeof(int), -1, 0uL));
		Setter.SetFieldValue(indentation);
	}
}
