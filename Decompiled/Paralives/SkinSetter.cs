using System;
using Setting;

public class SkinSetter : SetterAdHoc
{
	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public SkinSetter Reset()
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

	public void SetSkinType(ulong skinType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinType);
	}

	public SkinPropertySetter SkinProperties_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinProperties", typeof(SkinProperty[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinProperties", typeof(SkinProperty), index, guid));
		return new SkinPropertySetter
		{
			Setter = Setter
		};
	}

	public void SkinProperties_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinProperties", typeof(SkinProperty[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SkinProperties_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinProperties", typeof(SkinProperty[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter ParentSkins_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentSkins", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ParentSkins_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ParentSkins_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIsVisibleInSkinSelectionMenu(bool isVisibleInSkinSelectionMenu)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsVisibleInSkinSelectionMenu", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isVisibleInSkinSelectionMenu);
	}

	public ContextRequirementSetter VisibilityRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VisibilityRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VisibilityRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void VisibilityRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VisibilityRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void VisibilityRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VisibilityRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
