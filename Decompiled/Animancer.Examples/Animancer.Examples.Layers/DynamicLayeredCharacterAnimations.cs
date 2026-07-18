using UnityEngine;

namespace Animancer.Examples.Layers;

[AddComponentMenu("Animancer/Examples/Layers - Dynamic Layered Character Animations")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Layers/DynamicLayeredCharacterAnimations")]
public sealed class DynamicLayeredCharacterAnimations : MonoBehaviour
{
	[SerializeField]
	private LayeredAnimationManager _AnimationManager;

	[SerializeField]
	private ClipTransition _Idle;

	[SerializeField]
	private ClipTransition _Move;

	[SerializeField]
	private ClipTransition _Action;

	private void Awake()
	{
		_Action.Events.OnEnd = _AnimationManager.FadeOutUpperBody;
	}

	private void Update()
	{
		UpdateMovement();
		UpdateAction();
	}

	private void UpdateMovement()
	{
		if (ExampleInput.WASD.y > 0f)
		{
			_AnimationManager.PlayBase(_Move, canPlayActionFullBody: false);
		}
		else
		{
			_AnimationManager.PlayBase(_Idle, canPlayActionFullBody: true);
		}
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_AnimationManager.PlayAction(_Action);
		}
	}
}
