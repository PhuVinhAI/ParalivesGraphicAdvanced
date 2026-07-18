using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Spider Bot")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/SpiderBot")]
public sealed class SpiderBot : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _WakeUp;

	[SerializeReference]
	private ITransition _Move;

	private bool _IsMoving;

	public AnimancerComponent Animancer => _Animancer;

	public ITransition Move => _Move;

	public bool IsMoving
	{
		get
		{
			return _IsMoving;
		}
		set
		{
			if (value)
			{
				WakeUp();
			}
			else
			{
				GoToSleep();
			}
		}
	}

	private void Awake()
	{
		_WakeUp.Events.OnEnd = OnWakeUpEnd;
		_Animancer.Play(_WakeUp);
		_Animancer.Playable.PauseGraph();
		_Animancer.Evaluate();
	}

	private void OnWakeUpEnd()
	{
		if (_WakeUp.State.Speed > 0f)
		{
			_Animancer.Play(_Move);
		}
		else
		{
			_Animancer.Playable.PauseGraph();
		}
	}

	private void WakeUp()
	{
		if (!_IsMoving)
		{
			_IsMoving = true;
			_Animancer.Play(_WakeUp).Speed = 1f;
			_Animancer.Playable.UnpauseGraph();
		}
	}

	private void GoToSleep()
	{
		if (_IsMoving)
		{
			_IsMoving = false;
			AnimancerState animancerState = _Animancer.Play(_WakeUp);
			animancerState.Speed = -1f;
			if (animancerState.Weight == 0f || animancerState.NormalizedTime > 1f)
			{
				animancerState.NormalizedTime = 1f;
			}
		}
	}
}
