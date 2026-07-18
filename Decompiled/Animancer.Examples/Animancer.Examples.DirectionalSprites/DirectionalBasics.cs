using UnityEngine;

namespace Animancer.Examples.DirectionalSprites;

[AddComponentMenu("Animancer/Examples/Directional Sprites - Directional Basics")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.DirectionalSprites/DirectionalBasics")]
public sealed class DirectionalBasics : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private DirectionalAnimationSet _Idles;

	[SerializeField]
	private DirectionalAnimationSet _Walks;

	[SerializeField]
	private Vector2 _Facing = Vector2.down;

	private void Update()
	{
		Vector2 wASD = ExampleInput.WASD;
		if (wASD != default(Vector2))
		{
			_Facing = wASD;
			Play(_Walks);
			bool leftShiftHold = ExampleInput.LeftShiftHold;
			_Animancer.States.Current.Speed = ((!leftShiftHold) ? 1 : 2);
		}
		else
		{
			Play(_Idles);
		}
	}

	private void Play(DirectionalAnimationSet animations)
	{
		AnimationClip clip = animations.GetClip(_Facing);
		_Animancer.Play(clip);
	}
}
