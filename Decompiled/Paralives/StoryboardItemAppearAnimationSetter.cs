using Setting;
using UnityEngine;

public class StoryboardItemAppearAnimationSetter : SetterAdHoc
{
	public StoryboardItemAppearAnimationSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetAnimation(StoryboardItemVisibilityAnimation animation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Animation", typeof(StoryboardItemVisibilityAnimation), -1, 0uL));
		Setter.SetFieldValue(animation);
	}

	public void SetInvertOrder(bool invertOrder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InvertOrder", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(invertOrder);
	}

	public void SetPlayItemAppearAnimationTween(bool playItemAppearAnimationTween)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlayItemAppearAnimationTween", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(playItemAppearAnimationTween);
	}

	public void SetAssignedItemFiltering(StoryboardItemVisibilityAnimationAssignedItems assignedItemFiltering)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AssignedItemFiltering", typeof(StoryboardItemVisibilityAnimationAssignedItems), -1, 0uL));
		Setter.SetFieldValue(assignedItemFiltering);
	}

	public void SetStartDelayInSeconds(float startDelayInSeconds)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartDelayInSeconds", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startDelayInSeconds);
	}

	public void SetPivotPosition(Vector3 pivotPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PivotPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(pivotPosition);
	}

	public void SetPivotNormal(Vector3 pivotNormal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PivotNormal", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(pivotNormal);
	}
}
