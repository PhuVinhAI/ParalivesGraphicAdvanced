using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Character")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/Character")]
public sealed class Character : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private CharacterMovement _Movement;

	[SerializeField]
	private CharacterParameters _Parameters;

	[SerializeField]
	private CharacterState.StateMachine _StateMachine;

	public AnimancerComponent Animancer => _Animancer;

	public CharacterMovement Movement => _Movement;

	public CharacterParameters Parameters => _Parameters;

	public CharacterState.StateMachine StateMachine => _StateMachine;

	private void Awake()
	{
		StateMachine.InitializeAfterDeserialize();
	}

	public bool CheckMotionState()
	{
		CharacterState characterState = ((!Movement.IsGrounded) ? StateMachine.Airborne : ((Parameters.MovementDirection == default(Vector3)) ? StateMachine.DefaultState : StateMachine.Locomotion));
		if (characterState != StateMachine.CurrentState)
		{
			return StateMachine.TryResetState(characterState);
		}
		return false;
	}
}
