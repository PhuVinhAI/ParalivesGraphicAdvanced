using UnityEngine;

namespace Animancer.Examples.Basics;

[AddComponentMenu("Animancer/Examples/Basics - Play Animation On Enable")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Basics/PlayAnimationOnEnable")]
public sealed class PlayAnimationOnEnable : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _Animation;

	private void OnEnable()
	{
		_Animancer.Play(_Animation);
	}
}
