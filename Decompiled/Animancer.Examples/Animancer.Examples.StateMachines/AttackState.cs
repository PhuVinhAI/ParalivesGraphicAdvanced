using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Weapons - Attack State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/AttackState")]
public sealed class AttackState : CharacterState
{
	private int _AttackIndex = int.MaxValue;

	public Weapon Weapon => base.Character.Equipment.Weapon;

	public override bool CanEnterState
	{
		get
		{
			if (Weapon != null)
			{
				return Weapon.AttackAnimations.Length != 0;
			}
			return false;
		}
	}

	public override CharacterStatePriority Priority => CharacterStatePriority.Medium;

	private void OnEnable()
	{
		if (ShouldRestartCombo())
		{
			_AttackIndex = 0;
		}
		else
		{
			_AttackIndex++;
		}
		ClipTransition clipTransition = Weapon.AttackAnimations[_AttackIndex];
		clipTransition.Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
		base.Character.Animancer.Play(clipTransition);
	}

	private bool ShouldRestartCombo()
	{
		ClipTransition[] attackAnimations = Weapon.AttackAnimations;
		if (_AttackIndex >= attackAnimations.Length - 1)
		{
			return true;
		}
		ClipState state = attackAnimations[_AttackIndex].State;
		if (state == null || state.Weight == 0f)
		{
			return true;
		}
		return false;
	}
}
