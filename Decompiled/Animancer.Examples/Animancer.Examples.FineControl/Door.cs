using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Door")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/Door")]
[SelectionBase]
public sealed class Door : MonoBehaviour, IInteractable
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _Open;

	[SerializeField]
	[Range(0f, 1f)]
	private float _Openness;

	private void Awake()
	{
		AnimancerState animancerState = _Animancer.Play(_Open);
		animancerState.NormalizedTime = _Openness;
		_Animancer.Evaluate();
		_Animancer.Playable.PauseGraph();
		animancerState.Events.OnEnd = _Animancer.Playable.PauseGraph;
	}

	public void Interact()
	{
		AnimancerState animancerState = _Animancer.States[_Open];
		if (_Openness < 0.5f)
		{
			animancerState.Speed = 1f;
			_Openness = 1f;
		}
		else
		{
			animancerState.Speed = -1f;
			_Openness = 0f;
		}
		_Animancer.Playable.UnpauseGraph();
	}
}
