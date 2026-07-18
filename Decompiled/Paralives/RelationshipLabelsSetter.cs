using System.Collections.Generic;
using Setting;

public class RelationshipLabelsSetter : SetterBase
{
	public RelationshipLabelsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<RelationshipLabels>();
		Type = typeof(RelationshipLabels);
	}

	public RelationshipLabelSetter AllLabels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLabels", typeof(RelationshipLabel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLabels", typeof(RelationshipLabel), index, guid));
		return new RelationshipLabelSetter
		{
			Setter = this
		};
	}

	public void AllLabels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLabels", typeof(RelationshipLabel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllLabels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLabels", typeof(RelationshipLabel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public DefaultRelationshipLabelSetter DefaultRelationshipLabels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultRelationshipLabels", typeof(DefaultRelationshipLabel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultRelationshipLabels", typeof(DefaultRelationshipLabel), index, guid));
		return new DefaultRelationshipLabelSetter
		{
			Setter = this
		};
	}

	public void DefaultRelationshipLabels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultRelationshipLabels", typeof(DefaultRelationshipLabel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void DefaultRelationshipLabels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultRelationshipLabels", typeof(DefaultRelationshipLabel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultLabelMaxLevel(int defaultLabelMaxLevel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultLabelMaxLevel", typeof(int), -1, 0uL));
		SetFieldValue(defaultLabelMaxLevel);
	}

	public UlongAndGuidSetter RomanticSituationLabels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RomanticSituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("RomanticSituationLabels", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void RomanticSituationLabels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RomanticSituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void RomanticSituationLabels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RomanticSituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter FamilySituationLabels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FamilySituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("FamilySituationLabels", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void FamilySituationLabels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FamilySituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void FamilySituationLabels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FamilySituationLabels", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter LabelsParent_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsParent", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsParent", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void LabelsParent_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsParent", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void LabelsParent_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsParent", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter LabelsChild_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsChild", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsChild", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void LabelsChild_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsChild", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void LabelsChild_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsChild", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter LabelsSibling_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsSibling", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsSibling", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void LabelsSibling_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsSibling", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void LabelsSibling_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LabelsSibling", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetHouseholdMemberLabel(ulong householdMemberLabel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HouseholdMemberLabel", typeof(ulong), -1, 0uL));
		SetFieldValue(householdMemberLabel);
	}

	public void SetStrangerLabel(ulong strangerLabel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StrangerLabel", typeof(ulong), -1, 0uL));
		SetFieldValue(strangerLabel);
	}

	public void SetAllowCompleteLabelEdition(bool allowCompleteLabelEdition)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllowCompleteLabelEdition", typeof(bool), -1, 0uL));
		SetFieldValue(allowCompleteLabelEdition);
	}

	public RelationshipLabelsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
