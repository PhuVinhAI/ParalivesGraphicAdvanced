using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Brains - Move State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/MoveState")]
public sealed class MoveState : CharacterState
{
	[SerializeField]
	private float _TurnSpeed = 360f;

	[SerializeField]
	private float _ParameterFadeSpeed = 2f;

	[SerializeField]
	private LinearMixerTransition _Animation;

	private void OnEnable()
	{
		base.Character.Animancer.Play(_Animation);
		_Animation.State.Parameter = (base.Character.Parameters.WantsToRun ? 1 : 0);
	}

	private void Update()
	{
		UpdateSpeed();
		UpdateTurning();
	}

	private void UpdateSpeed()
	{
		int num = (base.Character.Parameters.WantsToRun ? 1 : 0);
		_Animation.State.Parameter = Mathf.MoveTowards(_Animation.State.Parameter, num, _ParameterFadeSpeed * Time.deltaTime);
	}

	private void UpdateTurning()
	{
		Vector3 movementDirection = base.Character.Parameters.MovementDirection;
		if (!(movementDirection == default(Vector3)))
		{
			float target = Mathf.Atan2(movementDirection.x, movementDirection.z) * 57.29578f;
			float maxDelta = _TurnSpeed * Time.deltaTime;
			Transform obj = base.Character.Animancer.transform;
			Vector3 eulerAngles = obj.eulerAngles;
			eulerAngles.y = Mathf.MoveTowardsAngle(eulerAngles.y, target, maxDelta);
			obj.eulerAngles = eulerAngles;
		}
	}
}
