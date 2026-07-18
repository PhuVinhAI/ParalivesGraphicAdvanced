using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - IK Puppet Target")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/IKPuppetTarget")]
public sealed class IKPuppetTarget : MonoBehaviour
{
	[SerializeField]
	private AvatarIKGoal _Type;

	[SerializeField]
	[Range(0f, 1f)]
	private float _PositionWeight = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _RotationWeight;

	public void UpdateAnimatorIK(Animator animator)
	{
		animator.SetIKPositionWeight(_Type, _PositionWeight);
		animator.SetIKRotationWeight(_Type, _RotationWeight);
		animator.SetIKPosition(_Type, base.transform.position);
		animator.SetIKRotation(_Type, base.transform.rotation);
	}
}
