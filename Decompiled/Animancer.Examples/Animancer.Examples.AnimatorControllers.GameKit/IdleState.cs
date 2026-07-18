using System;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Idle State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/IdleState")]
public sealed class IdleState : CharacterState
{
	[SerializeField]
	private ClipTransition _MainAnimation;

	[SerializeField]
	private float _FirstRandomizeDelay = 5f;

	[SerializeField]
	private float _MinRandomizeInterval;

	[SerializeField]
	private float _MaxRandomizeInterval = 20f;

	[SerializeField]
	private ClipTransition[] _RandomAnimations;

	private float _RandomizeTime;

	public override bool CanEnterState => base.Character.Movement.IsGrounded;

	private void Awake()
	{
		Action onEnd = PlayMainAnimation;
		for (int i = 0; i < _RandomAnimations.Length; i++)
		{
			_RandomAnimations[i].Events.OnEnd = onEnd;
		}
	}

	private void OnEnable()
	{
		PlayMainAnimation();
		_RandomizeTime += _FirstRandomizeDelay;
	}

	private void PlayMainAnimation()
	{
		_RandomizeTime = UnityEngine.Random.Range(_MinRandomizeInterval, _MaxRandomizeInterval);
		base.Character.Animancer.Play(_MainAnimation);
	}

	private void FixedUpdate()
	{
		if (!base.Character.CheckMotionState())
		{
			base.Character.Movement.UpdateSpeedControl();
			AnimancerState current = base.Character.Animancer.States.Current;
			if (current == _MainAnimation.State && current.Time >= _RandomizeTime)
			{
				PlayRandomAnimation();
			}
		}
	}

	private void PlayRandomAnimation()
	{
		int num = UnityEngine.Random.Range(0, _RandomAnimations.Length);
		ClipTransition transition = _RandomAnimations[num];
		base.Character.Animancer.Play(transition);
		CustomFade.Apply(base.Character.Animancer, Easing.Function.SineInOut);
	}
}
