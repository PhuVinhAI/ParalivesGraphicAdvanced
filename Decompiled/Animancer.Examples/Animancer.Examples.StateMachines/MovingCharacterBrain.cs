using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Brains - Moving Character Brain")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/MovingCharacterBrain")]
public sealed class MovingCharacterBrain : MonoBehaviour
{
	[SerializeField]
	private Character _Character;

	[SerializeField]
	private CharacterState _Move;

	[SerializeField]
	private CharacterState _Action;

	private void Update()
	{
		UpdateMovement();
		UpdateAction();
	}

	private void UpdateMovement()
	{
		Vector2 wASD = ExampleInput.WASD;
		if (wASD != default(Vector2))
		{
			Transform obj = Camera.main.transform;
			Vector3 forward = obj.forward;
			forward.y = 0f;
			forward.Normalize();
			Vector3 right = obj.right;
			right.y = 0f;
			right.Normalize();
			_Character.Parameters.MovementDirection = right * wASD.x + forward * wASD.y;
			_Character.StateMachine.TrySetState(_Move);
		}
		else
		{
			_Character.Parameters.MovementDirection = default(Vector3);
			_Character.StateMachine.TrySetDefaultState();
		}
		_Character.Parameters.WantsToRun = ExampleInput.LeftShiftHold;
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_Character.StateMachine.TryResetState(_Action);
		}
	}
}
