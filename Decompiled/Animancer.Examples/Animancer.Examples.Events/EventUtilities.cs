using System;
using UnityEngine;

namespace Animancer.Examples.Events;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Events/EventUtilities")]
public static class EventUtilities
{
	public static readonly Action LogCurrentEvent = delegate
	{
		Debug.Log("An AnimancerEvent was triggered:" + $"\n- Event: {AnimancerEvent.CurrentEvent}" + "\n- State: " + AnimancerEvent.CurrentState.GetDescription(), AnimancerEvent.CurrentState.Root?.Component as UnityEngine.Object);
	};

	public static readonly Action RestartCurrentState = delegate
	{
		AnimancerEvent.CurrentState.Time = 0f;
	};

	public static readonly Action PauseAtCurrentEvent = delegate
	{
		AnimancerEvent.CurrentState.IsPlaying = false;
		AnimancerEvent.CurrentState.NormalizedTime = AnimancerEvent.CurrentEvent.normalizedTime;
	};
}
