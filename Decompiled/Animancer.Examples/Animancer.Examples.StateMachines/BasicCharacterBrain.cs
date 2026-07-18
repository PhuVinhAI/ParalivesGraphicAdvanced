using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Characters - Basic Character Brain")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/BasicCharacterBrain")]
public sealed class BasicCharacterBrain : MonoBehaviour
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
		if (ExampleInput.WASD.y > 0f)
		{
			_Character.StateMachine.TrySetState(_Move);
		}
		else
		{
			_Character.StateMachine.TrySetDefaultState();
		}
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_Character.StateMachine.TryResetState(_Action);
		}
	}
}
