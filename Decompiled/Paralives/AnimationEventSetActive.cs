using Paralives.UIAnimations;
using UnityEngine;

public class AnimationEventSetActive : Paralives.UIAnimations.AnimationEvent
{
	public enum SetActiveAction
	{
		Active,
		Deactivate,
		Toggle
	}

	[HideInInspector]
	public SetActiveAction ActionSetActive;

	public override void ExecuteEvent()
	{
		GameObject gameObject = GetTarget<Transform>().gameObject;
		if (ActionSetActive == SetActiveAction.Active)
		{
			gameObject.SetActive(value: true);
		}
		else if (ActionSetActive == SetActiveAction.Deactivate)
		{
			gameObject.SetActive(value: false);
		}
		else if (ActionSetActive == SetActiveAction.Toggle)
		{
			gameObject.SetActive(!gameObject.activeInHierarchy);
		}
	}
}
