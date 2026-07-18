using Animancer.Examples.StateMachines;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers;

[AddComponentMenu("Animancer/Examples/Hybrid - Idle State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers/HybridIdleState")]
public sealed class HybridIdleState : CharacterState
{
	private HybridAnimancerComponent HybridAnimancer => (HybridAnimancerComponent)base.Character.Animancer;

	private void OnEnable()
	{
		HybridAnimancer.PlayController();
		HybridAnimancer.SetBool(Animations.IsMoving, value: false);
	}
}
