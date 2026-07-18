using UnityEngine;

namespace Animancer.Examples.Basics;

[AddComponentMenu("Animancer/Examples/Basics - Basic Movement Animations")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Basics/BasicMovementAnimations")]
public sealed class BasicMovementAnimations : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _Idle;

	[SerializeField]
	private AnimationClip _Move;

	private void Update()
	{
		if (ExampleInput.WASD.y > 0f)
		{
			_Animancer.Play(_Move);
		}
		else
		{
			_Animancer.Play(_Idle);
		}
	}
}
