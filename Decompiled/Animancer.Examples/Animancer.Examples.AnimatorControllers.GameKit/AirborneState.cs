using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Airborne State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/AirborneState")]
public sealed class AirborneState : CharacterState
{
	[SerializeField]
	private LinearMixerTransition _Animations;

	[SerializeField]
	private float _JumpSpeed = 10f;

	[SerializeField]
	private float _JumpAbortSpeed = 10f;

	[SerializeField]
	private float _TurnSpeedProportion = 5.4f;

	[SerializeField]
	private LandingState _LandingState;

	[SerializeField]
	private UnityEvent _PlayAudio;

	private bool _IsJumping;

	public override bool StickToGround => false;

	public override Vector3 RootMotion => base.Character.Parameters.MovementDirection * (base.Character.Parameters.ForwardSpeed * Time.deltaTime);

	private void OnEnable()
	{
		_IsJumping = false;
		base.Character.Animancer.Play(_Animations);
	}

	private void FixedUpdate()
	{
		if (_IsJumping)
		{
			if (base.Character.Parameters.VerticalSpeed <= 0f)
			{
				_IsJumping = false;
			}
		}
		else
		{
			if (_LandingState != null)
			{
				if (base.Character.StateMachine.TrySetState(_LandingState))
				{
					return;
				}
			}
			else if (base.Character.CheckMotionState())
			{
				return;
			}
			if (base.Character.Parameters.VerticalSpeed > 0f)
			{
				base.Character.Parameters.VerticalSpeed -= _JumpAbortSpeed * Time.deltaTime;
			}
		}
		_Animations.State.Parameter = base.Character.Parameters.VerticalSpeed;
		base.Character.Movement.UpdateSpeedControl();
		Vector3 movementDirection = base.Character.Parameters.MovementDirection;
		float speed = Vector3.Angle(base.Character.transform.forward, movementDirection) * (1f / 180f) * _TurnSpeedProportion * base.Character.Movement.CurrentTurnSpeed;
		base.Character.Movement.TurnTowards(movementDirection, speed);
	}

	public bool TryJump()
	{
		if (base.Character.Movement.IsGrounded && base.Character.StateMachine.TryResetState(this))
		{
			_IsJumping = true;
			base.Character.Parameters.VerticalSpeed = _JumpSpeed;
			_PlayAudio.Invoke();
			return true;
		}
		return false;
	}

	public void CancelJump()
	{
		_IsJumping = false;
	}
}
