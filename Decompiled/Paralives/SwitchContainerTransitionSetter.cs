public class SwitchContainerTransitionSetter : SetterAdHoc
{
	public SwitchContainerTransitionSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetCanTransition(bool canTransition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanTransition", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canTransition);
	}

	public void SetFadeInDuration(float fadeInDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeInDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fadeInDuration);
	}

	public void SetOnlyFadeInIfTrackWasAlreadyStarted(bool onlyFadeInIfTrackWasAlreadyStarted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyFadeInIfTrackWasAlreadyStarted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyFadeInIfTrackWasAlreadyStarted);
	}

	public void SetFadeOutDuration(float fadeOutDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeOutDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fadeOutDuration);
	}

	public void SetStopAudioUnitAfterFadeOut(bool stopAudioUnitAfterFadeOut)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StopAudioUnitAfterFadeOut", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(stopAudioUnitAfterFadeOut);
	}

	public void SetTransitionDuration(float transitionDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TransitionDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(transitionDuration);
	}
}
