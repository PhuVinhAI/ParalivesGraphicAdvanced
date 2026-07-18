using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Characters - Character")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/Character")]
[DefaultExecutionOrder(-10000)]
public sealed class Character : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private CharacterState.StateMachine _StateMachine;

	[SerializeField]
	private HealthPool _Health;

	[SerializeField]
	private CharacterParameters _Parameters;

	[SerializeField]
	private Equipment _Equipment;

	public AnimancerComponent Animancer => _Animancer;

	public CharacterState.StateMachine StateMachine => _StateMachine;

	public HealthPool Health => _Health;

	public CharacterParameters Parameters => _Parameters;

	public Equipment Equipment => _Equipment;

	private void Awake()
	{
		StateMachine.InitializeAfterDeserialize();
	}
}
