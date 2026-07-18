using System;

public class MeshDeformationSliderItemSetter : SetterAdHoc
{
	public ActionSetter ActionEquipDeformationMapTexture
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionEquipDeformationMapTexture", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionTestDeformation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionTestDeformation", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionEquipAlternateDeformationMapTexture
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionEquipAlternateDeformationMapTexture", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionTestAlternateDeformation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionTestAlternateDeformation", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public MeshDeformationSliderItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDeformationTargetGUID(ulong deformationTargetGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationTargetGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(deformationTargetGUID);
	}

	public void SetMultiplier(float multiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Multiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(multiplier);
	}

	public void SetInvert(bool invert)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Invert", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(invert);
	}

	public void SetStartRatio(float startRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startRatio);
	}

	public void SetEndRatio(float endRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endRatio);
	}

	public void SetUsesAlternateDeformation(bool usesAlternateDeformation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesAlternateDeformation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesAlternateDeformation);
	}

	public void SetAlternateDeformationGUID(ulong alternateDeformationGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlternateDeformationGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(alternateDeformationGUID);
	}
}
