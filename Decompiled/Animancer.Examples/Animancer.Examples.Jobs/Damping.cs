using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;

namespace Animancer.Examples.Jobs;

[AddComponentMenu("Animancer/Examples/Jobs - Damping")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Jobs/Damping")]
public sealed class Damping : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private Transform _EndBone;

	[SerializeField]
	private int _BoneCount = 1;

	private void Awake()
	{
		DampingJob data = new DampingJob
		{
			jointHandles = new NativeArray<TransformStreamHandle>(_BoneCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			localPositions = new NativeArray<Vector3>(_BoneCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			localRotations = new NativeArray<Quaternion>(_BoneCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			positions = new NativeArray<Vector3>(_BoneCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			velocities = new NativeArray<Vector3>(_BoneCount, Allocator.Persistent)
		};
		Animator animator = _Animancer.Animator;
		Transform transform = _EndBone;
		for (int num = _BoneCount - 1; num >= 0; num--)
		{
			data.jointHandles[num] = animator.BindStreamTransform(transform);
			data.localPositions[num] = transform.localPosition;
			data.localRotations[num] = transform.localRotation;
			data.positions[num] = transform.position;
			transform = transform.parent;
		}
		data.rootHandle = animator.BindStreamTransform(transform);
		_Animancer.Playable.InsertOutputJob(data);
		_Animancer.Playable.Disposables.Add(data.jointHandles);
		_Animancer.Playable.Disposables.Add(data.localPositions);
		_Animancer.Playable.Disposables.Add(data.localRotations);
		_Animancer.Playable.Disposables.Add(data.positions);
		_Animancer.Playable.Disposables.Add(data.velocities);
	}

	private void OnValidate()
	{
		if (_BoneCount < 1)
		{
			_BoneCount = 1;
		}
		else
		{
			if (!(_EndBone != null) || !(_Animancer != null) || !(_Animancer.Animator != null))
			{
				return;
			}
			Transform transform = _Animancer.Animator.transform;
			Transform transform2 = _EndBone;
			for (int i = 0; i < _BoneCount; i++)
			{
				transform2 = transform2.parent;
				if (transform2 == transform)
				{
					_BoneCount = i + 1;
					break;
				}
				if (transform2 == null)
				{
					_EndBone = null;
					Debug.LogWarning("The End Bone must be a child of the Animator.");
					break;
				}
			}
		}
	}
}
