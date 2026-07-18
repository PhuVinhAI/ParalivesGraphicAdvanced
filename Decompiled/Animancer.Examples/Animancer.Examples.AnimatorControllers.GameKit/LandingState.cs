using System;
using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Landing State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/LandingState")]
public sealed class LandingState : CharacterState
{
	[SerializeField]
	private MixerTransition2D _SoftLanding;

	[SerializeField]
	private ClipTransition _HardLanding;

	[SerializeField]
	private float _HardLandingForwardSpeed = 5f;

	[SerializeField]
	private float _HardLandingVerticalSpeed = -10f;

	[SerializeField]
	private UnityEvent _PlayAudio;

	private bool _IsSoftLanding;

	public override bool CanEnterState => base.Character.Movement.IsGrounded;

	public override bool FullMovementControl => _IsSoftLanding;

	private void Awake()
	{
		AnimancerEvent.Sequence events = _SoftLanding.Events;
		Action onEnd = (_HardLanding.Events.OnEnd = delegate
		{
			base.Character.CheckMotionState();
		});
		events.OnEnd = onEnd;
	}

	private void OnEnable()
	{
		base.Character.Parameters.ForwardSpeed = base.Character.Parameters.DesiredForwardSpeed;
		if (base.Character.Parameters.VerticalSpeed <= _HardLandingVerticalSpeed && base.Character.Parameters.ForwardSpeed >= _HardLandingForwardSpeed)
		{
			_IsSoftLanding = false;
			base.Character.Animancer.Play(_HardLanding);
		}
		else
		{
			_IsSoftLanding = true;
			base.Character.Animancer.Play(_SoftLanding);
			_SoftLanding.State.Parameter = new Vector2(base.Character.Parameters.ForwardSpeed, base.Character.Parameters.VerticalSpeed);
		}
		_PlayAudio.Invoke();
	}

	private void FixedUpdate()
	{
		if (base.Character.Movement.IsGrounded || !base.Character.StateMachine.TrySetState(base.Character.StateMachine.Airborne))
		{
			base.Character.Movement.UpdateSpeedControl();
			if (_IsSoftLanding)
			{
				Vector2 parameter = _SoftLanding.State.Parameter;
				parameter.x = base.Character.Parameters.ForwardSpeed;
				_SoftLanding.State.Parameter = parameter;
			}
		}
	}
}
