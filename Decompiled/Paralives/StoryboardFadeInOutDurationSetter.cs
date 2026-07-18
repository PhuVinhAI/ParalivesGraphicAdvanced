using Paralives.UIAnimations;

public class StoryboardFadeInOutDurationSetter : SetterAdHoc
{
	public StoryboardFadeInOutDurationSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetInDuration(float inDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(inDuration);
	}

	public void SetInEasing(AnimationEasing.EaseType inEasing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InEasing", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(inEasing);
	}

	public void SetOutDuration(float outDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(outDuration);
	}

	public void SetOutEasing(AnimationEasing.EaseType outEasing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutEasing", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(outEasing);
	}
}
