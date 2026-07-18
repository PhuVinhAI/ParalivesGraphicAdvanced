using System;
using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Weapons - Equip State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/EquipState")]
public sealed class EquipState : CharacterState
{
	private Action _OnUnequipEnd;

	public Weapon NextWeapon { get; set; }

	public Weapon CurrentWeapon => base.Character.Equipment.Weapon;

	public override bool CanEnterState
	{
		get
		{
			if (!base.enabled)
			{
				return NextWeapon != CurrentWeapon;
			}
			return false;
		}
	}

	public override CharacterStatePriority Priority => CharacterStatePriority.Medium;

	private void Awake()
	{
		_OnUnequipEnd = OnUnequipEnd;
		NextWeapon = CurrentWeapon;
	}

	private void OnEnable()
	{
		if (CurrentWeapon.UnequipAnimation.IsValid)
		{
			base.Character.Animancer.Play(CurrentWeapon.UnequipAnimation).Events.OnEnd = _OnUnequipEnd;
		}
		else
		{
			OnUnequipEnd();
		}
	}

	private void OnUnequipEnd()
	{
		base.Character.Equipment.Weapon = NextWeapon;
		if (CurrentWeapon.EquipAnimation.IsValid)
		{
			base.Character.Animancer.Play(CurrentWeapon.EquipAnimation).Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
		}
		else
		{
			base.Character.StateMachine.ForceSetDefaultState();
		}
	}
}
