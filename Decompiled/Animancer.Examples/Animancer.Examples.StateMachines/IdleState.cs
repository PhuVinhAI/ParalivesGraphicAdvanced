using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Characters - Idle State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/IdleState")]
public sealed class IdleState : CharacterState
{
	[SerializeField]
	private ClipTransition _Animation;

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
	}
}
