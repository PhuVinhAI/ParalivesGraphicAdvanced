using UnityEngine;

namespace Setting;

public class StoryboardItemAppearAnimation
{
	public StoryboardItemVisibilityAnimation Animation;

	public bool InvertOrder;

	public bool PlayItemAppearAnimationTween = true;

	public StoryboardItemVisibilityAnimationAssignedItems AssignedItemFiltering;

	public float StartDelayInSeconds;

	public Vector3 PivotPosition;

	public Vector3 PivotNormal = Vector3.right;
}
