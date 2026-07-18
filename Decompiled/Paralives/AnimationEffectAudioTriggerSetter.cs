public class AnimationEffectAudioTriggerSetter : SetterAdHoc
{
	public AnimationEffectAudioTriggerSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetStartTimePercentage(float startTimePercentage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartTimePercentage", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startTimePercentage);
	}

	public void SetSkinnable(bool skinnable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Skinnable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(skinnable);
	}

	public void SetAudioContainer(ulong audioContainer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioContainer);
	}

	public void SetSkinTag(ulong skinTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinTag);
	}

	public void SetStopAudioWhenActionStops(bool stopAudioWhenActionStops)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StopAudioWhenActionStops", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(stopAudioWhenActionStops);
	}

	public void SetStopAudioWhenInteractionStops(bool stopAudioWhenInteractionStops)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StopAudioWhenInteractionStops", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(stopAudioWhenInteractionStops);
	}
}
