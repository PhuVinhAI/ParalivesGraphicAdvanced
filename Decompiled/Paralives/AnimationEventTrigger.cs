using Paralives.UIAnimations;
using UnityEngine.Events;

public class AnimationEventTrigger : AnimationEvent
{
	public UnityEvent Event;

	public override void ExecuteEvent()
	{
		Event.Invoke();
	}
}
