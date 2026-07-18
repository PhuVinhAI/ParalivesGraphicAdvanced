using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;

namespace Animancer.Examples.Jobs;

[AddComponentMenu("Animancer/Examples/Jobs - Simple Lean")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Jobs/SimpleLeanComponent")]
public sealed class SimpleLeanComponent : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private Transform[] _Bones;

	private SimpleLean _Lean;

	[SerializeField]
	private Transform _Axis;

	public float Angle
	{
		get
		{
			return _Lean.Angle;
		}
		set
		{
			_Lean.Angle = value;
		}
	}

	private void Awake()
	{
		NativeArray<TransformStreamHandle> leanBones = AnimancerUtilities.ConvertToTransformStreamHandles(_Bones, _Animancer.Animator);
		_Lean = new SimpleLean(_Animancer.Playable, _Axis.forward, leanBones);
	}

	private void Update()
	{
		_Lean.Axis = _Axis.forward;
	}
}
