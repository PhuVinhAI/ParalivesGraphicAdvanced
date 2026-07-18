using UnityEngine;

namespace Animancer.Examples.Basics;

[AddComponentMenu("Animancer/Examples/Basics - Play Animation On Click")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Basics/PlayAnimationOnClick")]
public sealed class PlayAnimationOnClick : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _Idle;

	[SerializeField]
	private AnimationClip _Action;

	private void OnEnable()
	{
		_Animancer.Play(_Idle);
	}

	private void Update()
	{
		if (ExampleInput.LeftMouseUp)
		{
			AnimancerState animancerState = _Animancer.Play(_Action);
			animancerState.Time = 0f;
			animancerState.Events.OnEnd = OnEnable;
		}
	}
}
