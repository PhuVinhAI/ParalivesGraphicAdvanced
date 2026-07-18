using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Weapons - Weapon")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/Weapon")]
public sealed class Weapon : MonoBehaviour
{
	[SerializeField]
	private ClipTransition[] _AttackAnimations;

	[SerializeField]
	private ClipTransition _EquipAnimation;

	[SerializeField]
	private ClipTransition _UnequipAnimation;

	public ClipTransition[] AttackAnimations => _AttackAnimations;

	public ClipTransition EquipAnimation => _EquipAnimation;

	public ClipTransition UnequipAnimation => _UnequipAnimation;
}
