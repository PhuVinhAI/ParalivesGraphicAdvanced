using Animancer.FSM;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Game Kit Character Brain")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/GameKitCharacterBrain")]
public sealed class GameKitCharacterBrain : MonoBehaviour
{
	[SerializeField]
	private Character _Character;

	[SerializeField]
	private AirborneState _Jump;

	[SerializeField]
	private CharacterState _Attack;

	[SerializeField]
	private float _AttackInputTimeOut = 0.5f;

	private StateMachine<CharacterState>.InputBuffer _InputBuffer;

	private void Awake()
	{
		_InputBuffer = new StateMachine<CharacterState>.InputBuffer(_Character.StateMachine);
	}

	private void Update()
	{
		UpdateMovement();
		UpdateActions();
	}

	private void UpdateMovement()
	{
		Vector2 wASD = ExampleInput.WASD;
		if (wASD == default(Vector2))
		{
			_Character.Parameters.MovementDirection = default(Vector3);
			return;
		}
		Transform obj = Camera.main.transform;
		Vector3 forward = obj.forward;
		forward.y = 0f;
		forward.Normalize();
		Vector3 right = obj.right;
		right.y = 0f;
		right.Normalize();
		_Character.Parameters.MovementDirection = right * wASD.x + forward * wASD.y;
	}

	private void UpdateActions()
	{
		if (ExampleInput.SpaceDown)
		{
			_Jump.TryJump();
		}
		else if (ExampleInput.SpaceUp)
		{
			_Jump.CancelJump();
		}
		if (ExampleInput.LeftMouseDown)
		{
			_InputBuffer.Buffer(_Attack, _AttackInputTimeOut);
		}
		_InputBuffer.Update();
	}
}
