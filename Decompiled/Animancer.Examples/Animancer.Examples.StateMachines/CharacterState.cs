using System;
using Animancer.FSM;
using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Characters - Character State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/CharacterState")]
public abstract class CharacterState : StateBehaviour
{
	[Serializable]
	public class StateMachine : StateMachine<CharacterState>.WithDefault
	{
	}

	[SerializeField]
	private Character _Character;

	public Character Character => _Character;

	public virtual CharacterStatePriority Priority => CharacterStatePriority.Low;

	public virtual bool CanInterruptSelf => false;

	public override bool CanExitState
	{
		get
		{
			CharacterState nextState = _Character.StateMachine.NextState;
			if (nextState == this)
			{
				return CanInterruptSelf;
			}
			if (Priority == CharacterStatePriority.Low)
			{
				return true;
			}
			return nextState.Priority > Priority;
		}
	}
}
