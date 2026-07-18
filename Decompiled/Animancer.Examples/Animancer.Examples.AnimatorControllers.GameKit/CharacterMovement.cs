using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Character Movement")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/CharacterMovement")]
public sealed class CharacterMovement : MonoBehaviour
{
	[SerializeField]
	private Character _Character;

	[SerializeField]
	private CharacterController _CharacterController;

	[SerializeField]
	private bool _FullMovementControl = true;

	[SerializeField]
	private float _MaxSpeed = 8f;

	[SerializeField]
	private float _Acceleration = 20f;

	[SerializeField]
	private float _Deceleration = 25f;

	[SerializeField]
	private float _MinTurnSpeed = 400f;

	[SerializeField]
	private float _MaxTurnSpeed = 1200f;

	[SerializeField]
	private float _Gravity = 20f;

	[SerializeField]
	private float _StickingGravityProportion = 0.3f;

	public float MaxSpeed => _MaxSpeed;

	public float Acceleration => _Acceleration;

	public float Deceleration => _Deceleration;

	public float MinTurnSpeed => _MinTurnSpeed;

	public float MaxTurnSpeed => _MaxTurnSpeed;

	public float Gravity => _Gravity;

	public float StickingGravityProportion => _StickingGravityProportion;

	public bool IsGrounded { get; private set; }

	public Material GroundMaterial { get; private set; }

	public float CurrentTurnSpeed => Mathf.Lerp(MaxTurnSpeed, MinTurnSpeed, _Character.Parameters.ForwardSpeed / _Character.Parameters.DesiredForwardSpeed);

	public void UpdateSpeedControl()
	{
		Vector3 movementDirection = _Character.Parameters.MovementDirection;
		_Character.Parameters.DesiredForwardSpeed = movementDirection.magnitude * MaxSpeed;
		float num = ((movementDirection != default(Vector3)) ? Acceleration : Deceleration);
		_Character.Parameters.ForwardSpeed = Mathf.MoveTowards(_Character.Parameters.ForwardSpeed, _Character.Parameters.DesiredForwardSpeed, num * Time.deltaTime);
	}

	public bool GetTurnAngles(Vector3 direction, out float currentAngle, out float targetAngle)
	{
		if (direction == default(Vector3))
		{
			currentAngle = float.NaN;
			targetAngle = float.NaN;
			return false;
		}
		Transform transform = base.transform;
		currentAngle = transform.eulerAngles.y;
		targetAngle = Mathf.Atan2(direction.x, direction.z) * 57.29578f;
		return true;
	}

	public void TurnTowards(float currentAngle, float targetAngle, float speed)
	{
		currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, speed * Time.deltaTime);
		base.transform.eulerAngles = new Vector3(0f, currentAngle, 0f);
	}

	public void TurnTowards(Vector3 direction, float speed)
	{
		if (GetTurnAngles(direction, out var currentAngle, out var targetAngle))
		{
			TurnTowards(currentAngle, targetAngle, speed);
		}
	}

	private void OnAnimatorMove()
	{
		Vector3 movement = GetRootMotion();
		CheckGround(ref movement);
		UpdateGravity(ref movement);
		_CharacterController.Move(movement);
		IsGrounded = _CharacterController.isGrounded;
		base.transform.rotation *= _Character.Animancer.Animator.deltaRotation;
	}

	private Vector3 GetRootMotion()
	{
		Vector3 rootMotion = _Character.StateMachine.CurrentState.RootMotion;
		if (!_FullMovementControl || !_Character.StateMachine.CurrentState.FullMovementControl)
		{
			return rootMotion;
		}
		Vector3 movementDirection = _Character.Parameters.MovementDirection;
		movementDirection.y = 0f;
		if (movementDirection == default(Vector3))
		{
			return default(Vector3);
		}
		movementDirection.Normalize();
		float num = Vector3.Dot(movementDirection, rootMotion);
		return movementDirection * num;
	}

	private void CheckGround(ref Vector3 movement)
	{
		if (_CharacterController.isGrounded)
		{
			if (Physics.Raycast(new Ray(base.transform.position + 0.5f * Vector3.up, -Vector3.up), out var hitInfo, 1f, -1, QueryTriggerInteraction.Ignore))
			{
				movement = Vector3.ProjectOnPlane(movement, hitInfo.normal);
				Renderer componentInChildren = hitInfo.collider.GetComponentInChildren<Renderer>();
				GroundMaterial = (componentInChildren ? componentInChildren.sharedMaterial : null);
			}
			else
			{
				GroundMaterial = null;
			}
		}
	}

	private void UpdateGravity(ref Vector3 movement)
	{
		if (_CharacterController.isGrounded && _Character.StateMachine.CurrentState.StickToGround)
		{
			_Character.Parameters.VerticalSpeed = (0f - Gravity) * StickingGravityProportion;
		}
		else
		{
			_Character.Parameters.VerticalSpeed -= Gravity * Time.deltaTime;
		}
		movement.y += _Character.Parameters.VerticalSpeed * Time.deltaTime;
	}

	private void MeleeAttackStart(int throwing = 0)
	{
	}

	private void MeleeAttackEnd()
	{
	}
}
