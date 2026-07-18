using System;
using UnityEngine;

namespace Animancer.Examples.Locomotion;

[AddComponentMenu("Animancer/Examples/Locomotion - Root Motion")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Locomotion/RootMotion")]
public sealed class RootMotion : MonoBehaviour
{
	[Serializable]
	public class MotionTransition : ClipTransition
	{
		[SerializeField]
		[Tooltip("Should Root Motion be enabled when this animation plays?")]
		private bool _ApplyRootMotion;

		public override void Apply(AnimancerState state)
		{
			base.Apply(state);
			state.Root.Component.Animator.applyRootMotion = _ApplyRootMotion;
		}
	}

	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private float _MaxDistance;

	[SerializeField]
	private MotionTransition[] _Animations;

	private Vector3 _Start;

	private void OnEnable()
	{
		_Start = base.transform.position;
		Play(0);
	}

	public void Play(int index)
	{
		_Animancer.Play(_Animations[index]);
	}

	private void FixedUpdate()
	{
		if (Vector3.Distance(_Start, base.transform.position) > _MaxDistance)
		{
			base.transform.position = _Start;
		}
	}
}
