using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - IK Puppet")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/IKPuppet")]
public sealed class IKPuppet : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private Transform _BodyTarget;

	[SerializeField]
	private IKPuppetLookTarget _LookTarget;

	[SerializeField]
	private IKPuppetTarget[] _IKTargets;

	private void Awake()
	{
		_Animancer.Layers[0].ApplyAnimatorIK = true;
	}

	private void OnAnimatorIK(int layerIndex)
	{
		_Animancer.Animator.bodyPosition = _BodyTarget.position;
		_Animancer.Animator.bodyRotation = _BodyTarget.rotation;
		_LookTarget.UpdateAnimatorIK(_Animancer.Animator);
		for (int i = 0; i < _IKTargets.Length; i++)
		{
			_IKTargets[i].UpdateAnimatorIK(_Animancer.Animator);
		}
	}
}
