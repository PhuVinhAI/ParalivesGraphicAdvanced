using Setting;
using Unity.Mathematics;

public class GoalObjectiveSetter : SetterAdHoc
{
	public OutcomeSetter HelpOutcome
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HelpOutcome", typeof(Outcome), -1, 0uL));
			return new OutcomeSetter
			{
				Setter = Setter
			};
		}
	}

	public GoalObjectiveSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetDisplayNameParameters(float4 displayNameParameters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameParameters", typeof(float4), -1, 0uL));
		Setter.SetFieldValue(displayNameParameters);
	}

	public void SetObjectiveType(GoalObjectiveType objectiveType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ObjectiveType", typeof(GoalObjectiveType), -1, 0uL));
		Setter.SetFieldValue(objectiveType);
	}

	public void SetShowProgressionBar(bool showProgressionBar)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowProgressionBar", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showProgressionBar);
	}

	public ContextRequirementSetter FulfillmentRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void FulfillmentRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void FulfillmentRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetUsesThisRequirementToGiveLabels(bool usesThisRequirementToGiveLabels)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesThisRequirementToGiveLabels", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesThisRequirementToGiveLabels);
	}

	public void SetLotTypeToZoomIn(ulong lotTypeToZoomIn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotTypeToZoomIn", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotTypeToZoomIn);
	}

	public void SetLotCompanyToZoomIn(ulong lotCompanyToZoomIn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotCompanyToZoomIn", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotCompanyToZoomIn);
	}

	public void SetLotGUIDToZoomIn(ulong lotGUIDToZoomIn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotGUIDToZoomIn", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotGUIDToZoomIn);
	}

	public void SetItemGUID(ulong itemGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemGUID);
	}

	public void SetSkinGUID(ulong skinGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinGUID);
	}

	public void SetItemAmount(int itemAmount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemAmount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(itemAmount);
	}

	public void SetUseObjectiveDisplayNameAsDescription(bool useObjectiveDisplayNameAsDescription)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseObjectiveDisplayNameAsDescription", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useObjectiveDisplayNameAsDescription);
	}

	public void SetMoneyAmount(int moneyAmount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(moneyAmount);
	}
}
