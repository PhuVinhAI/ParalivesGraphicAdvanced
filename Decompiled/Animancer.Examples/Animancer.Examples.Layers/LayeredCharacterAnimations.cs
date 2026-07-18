using UnityEngine;

namespace Animancer.Examples.Layers;

[AddComponentMenu("Animancer/Examples/Layers - Layered Character Animations")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Layers/LayeredCharacterAnimations")]
public sealed class LayeredCharacterAnimations : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _Idle;

	[SerializeField]
	private ClipTransition _Move;

	[SerializeField]
	private ClipTransition _Action;

	[SerializeField]
	private AvatarMask _ActionMask;

	[SerializeField]
	private float _ActionFadeOutDuration = AnimancerPlayable.DefaultFadeDuration;

	private AnimancerLayer _BaseLayer;

	private AnimancerLayer _ActionLayer;

	private void Awake()
	{
		_BaseLayer = _Animancer.Layers[0];
		_ActionLayer = _Animancer.Layers[1];
		_ActionLayer.SetMask(_ActionMask);
		_Action.Events.OnEnd = OnActionEnd;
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
			_BaseLayer.Play(_Move);
		}
		else
		{
			_BaseLayer.Play(_Idle);
		}
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_ActionLayer.Play(_Action);
		}
	}

	private void OnActionEnd()
	{
		_ActionLayer.StartFade(0f, _ActionFadeOutDuration);
	}
}
