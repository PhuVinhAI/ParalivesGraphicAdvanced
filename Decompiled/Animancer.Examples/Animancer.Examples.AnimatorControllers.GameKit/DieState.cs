using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Die State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/DieState")]
public sealed class DieState : CharacterState
{
	[SerializeField]
	private ClipTransition _Animation;

	[SerializeField]
	private CharacterState _RespawnState;

	[SerializeField]
	private UnityEvent _OnEnterState;

	[SerializeField]
	private UnityEvent _OnExitState;

	public override bool FullMovementControl => false;

	public override bool CanExitState => false;

	private void Awake()
	{
		_Animation.Events.OnEnd = _RespawnState.ForceEnterState;
	}

	public void OnDeath()
	{
		base.Character.StateMachine.ForceSetState(this);
	}

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
		base.Character.Parameters.ForwardSpeed = 0f;
		_OnEnterState.Invoke();
	}

	private void OnDisable()
	{
		_OnExitState.Invoke();
	}
}
