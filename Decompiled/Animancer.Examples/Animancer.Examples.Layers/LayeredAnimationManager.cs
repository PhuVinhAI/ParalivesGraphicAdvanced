using UnityEngine;

namespace Animancer.Examples.Layers;

[AddComponentMenu("Animancer/Examples/Layers - Layered Animation Manager")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Layers/LayeredAnimationManager")]
public sealed class LayeredAnimationManager : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AvatarMask _ActionMask;

	[SerializeField]
	private float _ActionFadeDuration = AnimancerPlayable.DefaultFadeDuration;

	private AnimancerLayer _BaseLayer;

	private AnimancerLayer _ActionLayer;

	private bool _CanPlayActionFullBody;

	private void Awake()
	{
		_BaseLayer = _Animancer.Layers[0];
		_ActionLayer = _Animancer.Layers[1];
		_ActionLayer.SetMask(_ActionMask);
	}

	public void PlayBase(ITransition transition, bool canPlayActionFullBody)
	{
		_CanPlayActionFullBody = canPlayActionFullBody;
		if (_CanPlayActionFullBody && _ActionLayer.TargetWeight > 0f)
		{
			PlayActionFullBody(_ActionFadeDuration);
		}
		else
		{
			_BaseLayer.Play(transition);
		}
	}

	public void PlayAction(ITransition transition)
	{
		_ActionLayer.Play(transition);
		if (_CanPlayActionFullBody)
		{
			PlayActionFullBody(transition.FadeDuration);
		}
	}

	private void PlayActionFullBody(float fadeDuration)
	{
		AnimancerState currentState = _ActionLayer.CurrentState;
		_BaseLayer.Play(currentState.Clip, fadeDuration).NormalizedTime = currentState.NormalizedTime;
	}

	public void FadeOutUpperBody()
	{
		_ActionLayer.StartFade(0f, _ActionFadeDuration);
	}
}
