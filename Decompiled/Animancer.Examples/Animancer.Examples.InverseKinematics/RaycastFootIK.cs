using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - Raycast Foot IK")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/RaycastFootIK")]
public sealed class RaycastFootIK : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private float _RaycastOriginY = 0.5f;

	[SerializeField]
	private float _RaycastEndY = -0.2f;

	private Transform _LeftFoot;

	private Transform _RightFoot;

	private AnimatedFloat _FootWeights;

	public bool ApplyAnimatorIK
	{
		get
		{
			return _Animancer.Layers[0].ApplyAnimatorIK;
		}
		set
		{
			_Animancer.Layers[0].ApplyAnimatorIK = value;
		}
	}

	private void Awake()
	{
		_LeftFoot = _Animancer.Animator.GetBoneTransform(HumanBodyBones.LeftFoot);
		_RightFoot = _Animancer.Animator.GetBoneTransform(HumanBodyBones.RightFoot);
		_FootWeights = new AnimatedFloat(_Animancer, "LeftFootIK", "RightFootIK");
		ApplyAnimatorIK = true;
	}

	private void OnAnimatorIK(int layerIndex)
	{
		UpdateFootIK(_LeftFoot, AvatarIKGoal.LeftFoot, _FootWeights[0], _Animancer.Animator.leftFeetBottomHeight);
		UpdateFootIK(_RightFoot, AvatarIKGoal.RightFoot, _FootWeights[1], _Animancer.Animator.rightFeetBottomHeight);
	}

	private void UpdateFootIK(Transform footTransform, AvatarIKGoal goal, float weight, float footBottomHeight)
	{
		Animator animator = _Animancer.Animator;
		animator.SetIKPositionWeight(goal, weight);
		animator.SetIKRotationWeight(goal, weight);
		if (weight != 0f)
		{
			Quaternion iKRotation = animator.GetIKRotation(goal);
			Vector3 vector = iKRotation * Vector3.up;
			Vector3 position = footTransform.position;
			position += vector * _RaycastOriginY;
			float num = _RaycastOriginY - _RaycastEndY;
			if (Physics.Raycast(position, -vector, out var hitInfo, num))
			{
				position = hitInfo.point;
				position += vector * footBottomHeight;
				animator.SetIKPosition(goal, position);
				Vector3 axis = Vector3.Cross(vector, hitInfo.normal);
				iKRotation = Quaternion.AngleAxis(Vector3.Angle(vector, hitInfo.normal), axis) * iKRotation;
				animator.SetIKRotation(goal, iKRotation);
			}
			else
			{
				position += vector * (footBottomHeight - num);
				animator.SetIKPosition(goal, position);
			}
		}
	}
}
