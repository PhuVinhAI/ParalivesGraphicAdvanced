using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Brains - Root Motion Redirect")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/RootMotionRedirect")]
public sealed class RootMotionRedirect : MonoBehaviour
{
	[SerializeField]
	private Rigidbody _Rigidbody;

	[SerializeField]
	private Animator _Animator;

	private void OnAnimatorMove()
	{
		if (_Animator.applyRootMotion)
		{
			_Rigidbody.MovePosition(_Rigidbody.position + _Animator.deltaPosition);
			_Rigidbody.MoveRotation(_Rigidbody.rotation * _Animator.deltaRotation);
		}
	}
}
