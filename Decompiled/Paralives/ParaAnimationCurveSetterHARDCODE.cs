using UnityEngine;

public class ParaAnimationCurveSetterHARDCODE : SetterAdHoc
{
	public void SetResolution(int resolution)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Resolution", typeof(int), -1, 0uL));
		Setter.SetFieldValue(resolution);
	}

	public void SetPreWrapMode(WrapMode preWrapMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PreWrapMode", typeof(WrapMode), -1, 0uL));
		Setter.SetFieldValue(preWrapMode);
	}

	public void SetPostWrapMode(WrapMode postWrapMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PostWrapMode", typeof(WrapMode), -1, 0uL));
		Setter.SetFieldValue(postWrapMode);
	}

	public ParaKeyframeSetterHARDCODE Keys_GetAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Keys", typeof(ParaKeyframe[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Keys", typeof(ParaKeyframe), index, 0uL));
		return new ParaKeyframeSetterHARDCODE
		{
			Setter = Setter
		};
	}

	public void Keys_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Keys", typeof(ParaKeyframe[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Keys_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Keys", typeof(ParaKeyframe[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
