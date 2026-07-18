using System;
using Setting;

public class TraitSetter : SetterAdHoc
{
	public ActionSetter ActionShowPunnetSquare
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionShowPunnetSquare", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public TraitSetter Reset()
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

	public void SetPhenotypeBehaviorType(PhenotypeBehaviorType phenotypeBehaviorType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypeBehaviorType", typeof(PhenotypeBehaviorType), -1, 0uL));
		Setter.SetFieldValue(phenotypeBehaviorType);
	}

	public UlongAndGuidSetter PhenotypesReferences_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypesReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypesReferences", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void PhenotypesReferences_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypesReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void PhenotypesReferences_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypesReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetPreciseParentChance(int preciseParentChance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PreciseParentChance", typeof(int), -1, 0uL));
		Setter.SetFieldValue(preciseParentChance);
	}

	public void SetAffectedEquipmentTag(ulong affectedEquipmentTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedEquipmentTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(affectedEquipmentTag);
	}

	public void SetGlobalColorTag(ulong globalColorTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(globalColorTag);
	}

	public void SetSwatchGroup(ulong swatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGroup);
	}

	public void SetIsAsymmetric(bool isAsymmetric)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsAsymmetric", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isAsymmetric);
	}
}
