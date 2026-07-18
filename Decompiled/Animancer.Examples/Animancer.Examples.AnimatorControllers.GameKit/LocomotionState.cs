using System;
using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Locomotion State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/LocomotionState")]
public sealed class LocomotionState : CharacterState
{
	[SerializeField]
	private LinearMixerTransition _LocomotionMixer;

	[SerializeField]
	private ClipTransition _QuickTurnLeft;

	[SerializeField]
	private ClipTransition _QuickTurnRight;

	[SerializeField]
	private float _QuickTurnMoveSpeed = 2f;

	[SerializeField]
	private float _QuickTurnAngle = 145f;

	private AnimatedFloat _FootFall;

	[SerializeField]
	private UnityEvent _PlayFootstepAudio;

	private bool _CanPlayAudio;

	private bool _IsPlayingAudio;

	public override bool CanEnterState => base.Character.Movement.IsGrounded;

	private void Awake()
	{
		AnimancerEvent.Sequence events = _QuickTurnLeft.Events;
		Action onEnd = (_QuickTurnRight.Events.OnEnd = delegate
		{
			base.Character.Animancer.Play(_LocomotionMixer);
		});
		events.OnEnd = onEnd;
		_FootFall = new AnimatedFloat(base.Character.Animancer, "FootFall");
	}

	private void OnEnable()
	{
		base.Character.Animancer.Play(_LocomotionMixer);
	}

	private void FixedUpdate()
	{
		if (!base.Character.CheckMotionState())
		{
			base.Character.Movement.UpdateSpeedControl();
			_LocomotionMixer.State.Parameter = base.Character.Parameters.ForwardSpeed;
			UpdateRotation();
			UpdateAudio();
		}
	}

	private void UpdateRotation()
	{
		if (!_LocomotionMixer.State.IsActive || !base.Character.Movement.GetTurnAngles(base.Character.Parameters.MovementDirection, out var currentAngle, out var targetAngle))
		{
			return;
		}
		if (base.Character.Parameters.ForwardSpeed > _QuickTurnMoveSpeed)
		{
			float num = Mathf.DeltaAngle(currentAngle, targetAngle);
			if (Mathf.Abs(num) > _QuickTurnAngle)
			{
				ClipTransition clipTransition = ((num < 0f) ? _QuickTurnLeft : _QuickTurnRight);
				if (clipTransition.State == null || clipTransition.State.Weight == 0f)
				{
					base.Character.Animancer.Play(clipTransition);
					return;
				}
			}
		}
		base.Character.Movement.TurnTowards(currentAngle, targetAngle, base.Character.Movement.CurrentTurnSpeed);
	}

	private void UpdateAudio()
	{
		float value = _FootFall.Value;
		if (value > 0.01f && !_IsPlayingAudio && _CanPlayAudio)
		{
			_IsPlayingAudio = true;
			_CanPlayAudio = false;
			_PlayFootstepAudio.Invoke();
		}
		else if (_IsPlayingAudio)
		{
			_IsPlayingAudio = false;
		}
		else if (value < 0.01f && !_CanPlayAudio)
		{
			_CanPlayAudio = true;
		}
	}
}
