using UnityEngine;

namespace Animancer.Examples.Basics;

[AddComponentMenu("Animancer/Examples/Basics - Play Transition On Click")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Basics/PlayTransitionOnClick")]
public sealed class PlayTransitionOnClick : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _Idle;

	[SerializeField]
	private ClipTransition _Action;

	private void OnEnable()
	{
		_Action.Events.OnEnd = OnActionEnd;
		_Animancer.Play(_Idle);
	}

	private void OnActionEnd()
	{
		_Animancer.Play(_Idle);
	}

	private void Update()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_Animancer.Play(_Action);
		}
	}
}
