using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Flinch State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/FlinchState")]
public sealed class FlinchState : CharacterState
{
	[SerializeField]
	private MixerTransition2D _Animation;

	[SerializeField]
	private LayerMask _EnemyLayers;

	[SerializeField]
	private float _EnemyCheckRadius = 1f;

	public override bool FullMovementControl => false;

	public override bool CanExitState => false;

	private void Awake()
	{
		_Animation.Events.OnEnd = base.Character.StateMachine.ForceSetDefaultState;
	}

	public void OnDamageReceived()
	{
		base.Character.StateMachine.ForceSetState(this);
	}

	private void OnEnable()
	{
		base.Character.Parameters.ForwardSpeed = 0f;
		base.Character.Animancer.Play(_Animation);
		Vector3 rhs = DetermineHitDirection();
		_Animation.State.Parameter = new Vector2(Vector3.Dot(base.Character.Animancer.transform.right, rhs), Vector3.Dot(base.Character.Animancer.transform.forward, rhs));
	}

	private Vector3 DetermineHitDirection()
	{
		Vector3 position = base.Character.transform.position;
		float num = float.PositiveInfinity;
		Vector3 vector = default(Vector3);
		Collider[] array = Physics.OverlapSphere(position, _EnemyCheckRadius, _EnemyLayers);
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector2 = array[i].transform.position - position;
			float magnitude = vector2.magnitude;
			if (num > magnitude)
			{
				num = magnitude;
				vector = vector2;
			}
		}
		return vector.normalized;
	}
}
