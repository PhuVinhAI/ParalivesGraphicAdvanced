using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Characters - Action State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/ActionState")]
public sealed class ActionState : CharacterState
{
	[SerializeField]
	private ClipTransition _Animation;

	public override CharacterStatePriority Priority => CharacterStatePriority.Medium;

	public override bool CanInterruptSelf => true;

	private void Awake()
	{
		_Animation.Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
	}

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
	}
}
