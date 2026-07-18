using System;
using Animancer.FSM;
using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Weapons - Weapons Character Brain")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/WeaponsCharacterBrain")]
public sealed class WeaponsCharacterBrain : MonoBehaviour
{
	[SerializeField]
	private Character _Character;

	[SerializeField]
	private CharacterState _Move;

	[SerializeField]
	private CharacterState _Attack;

	[SerializeField]
	private float _InputTimeOut = 0.5f;

	[SerializeField]
	private EquipState _Equip;

	[SerializeField]
	private Weapon[] _Weapons;

	private StateMachine<CharacterState>.InputBuffer _InputBuffer;

	private void Awake()
	{
		_InputBuffer = new StateMachine<CharacterState>.InputBuffer(_Character.StateMachine);
	}

	private void Update()
	{
		UpdateMovement();
		UpdateEquip();
		UpdateAction();
		_InputBuffer.Update();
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

	private void UpdateEquip()
	{
		if (ExampleInput.RightMouseDown)
		{
			int num = Array.IndexOf(_Weapons, _Character.Equipment.Weapon);
			num++;
			if (num >= _Weapons.Length)
			{
				num = 0;
			}
			_Equip.NextWeapon = _Weapons[num];
			_InputBuffer.Buffer(_Equip, _InputTimeOut);
		}
	}

	private void UpdateAction()
	{
		if (ExampleInput.LeftMouseDown)
		{
			_InputBuffer.Buffer(_Attack, _InputTimeOut);
		}
	}
}
