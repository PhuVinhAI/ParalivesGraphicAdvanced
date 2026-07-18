using UnityEngine;

namespace Animancer.Examples.AnimatorControllers;

[AddComponentMenu("Animancer/Examples/Animator Controllers - Hybrid Basics")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers/HybridBasics")]
public sealed class HybridBasics : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _SeparateAnimation;

	private static readonly int MoveParameterID = Animator.StringToHash("Move");

	private void Awake()
	{
	}

	public void SetMove(bool move)
	{
		if (_Animancer is HybridAnimancerComponent hybridAnimancerComponent)
		{
			hybridAnimancerComponent.SetBool(MoveParameterID, move);
		}
		else
		{
			_Animancer.Animator.SetBool(MoveParameterID, move);
		}
	}

	public void PlaySeparateAnimation()
	{
		_Animancer.Play(_SeparateAnimation);
	}

	public void PlayAnimatorController()
	{
		if (_Animancer is HybridAnimancerComponent hybridAnimancerComponent)
		{
			hybridAnimancerComponent.Play(hybridAnimancerComponent.Controller, 0f);
		}
		else
		{
			_Animancer.Stop();
		}
	}

	public void FadeSeparateAnimation()
	{
		_Animancer.Play(_SeparateAnimation, 0.25f);
	}

	public void FadeAnimatorController()
	{
		if (_Animancer is HybridAnimancerComponent hybridAnimancerComponent)
		{
			hybridAnimancerComponent.PlayController();
		}
		else
		{
			_Animancer.Layers[0].StartFade(0f, 0.25f);
		}
	}
}
