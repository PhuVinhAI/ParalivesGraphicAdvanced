using Animancer.Examples.StateMachines;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers;

[AddComponentMenu("Animancer/Examples/Hybrid - Move State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers/HybridMoveState")]
public sealed class HybridMoveState : CharacterState
{
	[SerializeField]
	private float _TurnSpeed = 360f;

	[SerializeField]
	private float _ParameterFadeSpeed = 2f;

	private float _MoveBlend;

	private HybridAnimancerComponent HybridAnimancer => (HybridAnimancerComponent)base.Character.Animancer;

	private void OnEnable()
	{
		HybridAnimancer.PlayController();
		HybridAnimancer.SetBool(Animations.IsMoving, value: true);
		_MoveBlend = (base.Character.Parameters.WantsToRun ? 1 : 0);
	}

	private void Update()
	{
		UpdateAnimation();
		UpdateTurning();
	}

	private void UpdateAnimation()
	{
		int num = (base.Character.Parameters.WantsToRun ? 1 : 0);
		_MoveBlend = Mathf.MoveTowards(_MoveBlend, num, _ParameterFadeSpeed * Time.deltaTime);
		HybridAnimancer.SetFloat(Animations.MoveBlend, _MoveBlend);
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
