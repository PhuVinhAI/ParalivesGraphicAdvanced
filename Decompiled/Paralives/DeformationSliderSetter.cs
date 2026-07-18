using System;
using Setting;

public class DeformationSliderSetter : SetterAdHoc
{
	public ActionSetter ActionDisable
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDisable", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public DeformationSliderSetter Reset()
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

	public void SetCharacterModelGUID(ulong characterModelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModelGUID);
	}

	public void SetIsSexTraitGenetics(bool isSexTraitGenetics)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsSexTraitGenetics", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isSexTraitGenetics);
	}

	public void SetGeneticsSexRanges(ulong geneticsSexRanges)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsSexRanges", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(geneticsSexRanges);
	}

	public void SetGeneticsFloatTraitType(ulong geneticsFloatTraitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsFloatTraitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(geneticsFloatTraitType);
	}

	public void SetGeneticsGroup(ulong geneticsGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(geneticsGroup);
	}

	public void SetDefaultValue(float defaultValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultValue);
	}

	public MeshDeformationSliderItemSetter MeshDeformationSliderItems_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshDeformationSliderItems", typeof(MeshDeformationSliderItem[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshDeformationSliderItems", typeof(MeshDeformationSliderItem), index, guid));
		return new MeshDeformationSliderItemSetter
		{
			Setter = Setter
		};
	}

	public void MeshDeformationSliderItems_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshDeformationSliderItems", typeof(MeshDeformationSliderItem[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MeshDeformationSliderItems_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshDeformationSliderItems", typeof(MeshDeformationSliderItem[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public BoneDeformationSliderItemSetter BoneDeformationSliderItems_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneDeformationSliderItems", typeof(BoneDeformationSliderItem[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneDeformationSliderItems", typeof(BoneDeformationSliderItem), index, guid));
		return new BoneDeformationSliderItemSetter
		{
			Setter = Setter
		};
	}

	public void BoneDeformationSliderItems_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneDeformationSliderItems", typeof(BoneDeformationSliderItem[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void BoneDeformationSliderItems_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneDeformationSliderItems", typeof(BoneDeformationSliderItem[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOnlyApplyIfDeformationIsActive(ulong onlyApplyIfDeformationIsActive)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyApplyIfDeformationIsActive", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(onlyApplyIfDeformationIsActive);
	}

	public RangeLimitersToApplySetter RangeLimiters_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiters", typeof(RangeLimitersToApply[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiters", typeof(RangeLimitersToApply), index, guid));
		return new RangeLimitersToApplySetter
		{
			Setter = Setter
		};
	}

	public void RangeLimiters_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiters", typeof(RangeLimitersToApply[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RangeLimiters_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiters", typeof(RangeLimitersToApply[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetTestValue(float testValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TestValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(testValue);
	}
}
