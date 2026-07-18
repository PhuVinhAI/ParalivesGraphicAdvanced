using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Interruptions - Flinch State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/FlinchState")]
public sealed class FlinchState : CharacterState
{
	[SerializeField]
	private ClipTransition _Animation;

	public override CharacterStatePriority Priority => CharacterStatePriority.High;

	public override bool CanInterruptSelf => true;

	private void Awake()
	{
		_Animation.Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
		base.Character.Health.OnHitReceived += delegate
		{
			base.Character.StateMachine.TryResetState(this);
		};
	}

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
	}
}
