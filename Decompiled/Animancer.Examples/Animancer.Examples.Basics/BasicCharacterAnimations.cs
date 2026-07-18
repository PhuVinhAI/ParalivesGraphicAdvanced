using UnityEngine;

namespace Animancer.Examples.Basics;

[AddComponentMenu("Animancer/Examples/Basics - Basic Character Animations")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Basics/BasicCharacterAnimations")]
public sealed class BasicCharacterAnimations : MonoBehaviour
{
	private enum State
	{
		NotActing,
		Acting
	}

	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _Idle;

	[SerializeField]
	private ClipTransition _Move;

	[SerializeField]
	private ClipTransition _Action;

	private State _CurrentState;

	private void Awake()
	{
		_Action.Events.OnEnd = OnActionEnd;
	}

	private void OnActionEnd()
	{
		_CurrentState = State.NotActing;
		UpdateMovement();
	}

	private void Update()
	{
		switch (_CurrentState)
		{
		case State.NotActing:
			UpdateMovement();
			UpdateAction();
			break;
		case State.Acting:
			UpdateAction();
			break;
		}
	}

	private void UpdateMovement()
	{
		if (ExampleInput.WASD.y > 0f)
		{
			_Animancer.Play(_Move);
		}
		else
		{
			_Animancer.Play(_Idle);
		}
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseUp)
		{
			_CurrentState = State.Acting;
			_Animancer.Play(_Action);
		}
	}
}
