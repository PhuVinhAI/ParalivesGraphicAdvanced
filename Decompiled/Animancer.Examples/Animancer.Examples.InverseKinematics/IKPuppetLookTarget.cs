using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - IK Puppet Look Target")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/IKPuppetLookTarget")]
public sealed class IKPuppetLookTarget : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _Weight = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _BodyWeight = 0.3f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _HeadWeight = 0.6f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _EyesWeight = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _ClampWeight = 0.5f;

	public void UpdateAnimatorIK(Animator animator)
	{
		animator.SetLookAtWeight(_Weight, _BodyWeight, _HeadWeight, _EyesWeight, _ClampWeight);
		animator.SetLookAtPosition(base.transform.position);
	}
}
