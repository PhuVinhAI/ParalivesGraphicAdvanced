using System;
using Animancer.FSM;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Character State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/CharacterState")]
public abstract class CharacterState : StateBehaviour, IOwnedState<CharacterState>, IState
{
	[Serializable]
	public class StateMachine : StateMachine<CharacterState>.WithDefault
	{
		[SerializeField]
		private CharacterState _Locomotion;

		[SerializeField]
		private CharacterState _Airborne;

		public CharacterState Locomotion => _Locomotion;

		public CharacterState Airborne => _Airborne;
	}

	[SerializeField]
	private Character _Character;

	public Character Character => _Character;

	public StateMachine<CharacterState> OwnerStateMachine => _Character.StateMachine;

	public virtual bool StickToGround => true;

	public virtual Vector3 RootMotion => _Character.Animancer.Animator.deltaPosition;

	public virtual bool FullMovementControl => true;
}
