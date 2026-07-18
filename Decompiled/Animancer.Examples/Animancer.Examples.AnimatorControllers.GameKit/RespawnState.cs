using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Respawn State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/RespawnState")]
public sealed class RespawnState : CharacterState
{
	[SerializeField]
	private ClipTransition _Animation;

	[SerializeField]
	private UnityEvent _OnEnterState;

	[SerializeField]
	private UnityEvent _OnExitState;

	private Vector3 _StartingPosition;

	public override bool CanExitState => false;

	private void Awake()
	{
		_Animation.Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
		_StartingPosition = base.transform.position;
	}

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
		base.Character.transform.position = _StartingPosition;
		_OnEnterState.Invoke();
	}

	private void OnDisable()
	{
		_OnExitState.Invoke();
	}
}
