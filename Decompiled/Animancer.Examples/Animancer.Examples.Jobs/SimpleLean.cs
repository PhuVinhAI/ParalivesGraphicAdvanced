using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;

namespace Animancer.Examples.Jobs;

public sealed class SimpleLean : AnimancerJob<SimpleLean.Job>, IDisposable
{
	public struct Job : IAnimationJob
	{
		public TransformStreamHandle root;

		public NativeArray<TransformStreamHandle> bones;

		public Vector3 axis;

		public NativeArray<float> angle;

		public void ProcessRootMotion(AnimationStream stream)
		{
		}

		public void ProcessAnimation(AnimationStream stream)
		{
			float num = angle[0] / (float)bones.Length;
			Vector3 vector = root.GetRotation(stream) * axis;
			Quaternion quaternion = Quaternion.AngleAxis(num, vector);
			for (int num2 = bones.Length - 1; num2 >= 0; num2--)
			{
				TransformStreamHandle transformStreamHandle = bones[num2];
				transformStreamHandle.SetRotation(stream, quaternion * transformStreamHandle.GetRotation(stream));
			}
		}
	}

	public Vector3 Axis
	{
		get
		{
			return _Job.axis;
		}
		set
		{
			if (!(_Job.axis == value))
			{
				_Job.axis = value;
				_Playable.SetJobData(_Job);
			}
		}
	}

	public float Angle
	{
		get
		{
			return _Job.angle[0];
		}
		set
		{
			_Job.angle[0] = value;
		}
	}

	public SimpleLean(AnimancerPlayable animancer, Vector3 axis, NativeArray<TransformStreamHandle> leanBones)
	{
		Animator animator = animancer.Component.Animator;
		_Job = new Job
		{
			root = animator.BindStreamTransform(animator.transform),
			bones = leanBones,
			axis = axis,
			angle = AnimancerUtilities.CreateNativeReference<float>()
		};
		CreatePlayable(animancer);
		animancer.Disposables.Add(this);
	}

	void IDisposable.Dispose()
	{
		Dispose();
	}

	private void Dispose()
	{
		if (_Job.angle.IsCreated)
		{
			_Job.angle.Dispose();
		}
		if (_Job.bones.IsCreated)
		{
			_Job.bones.Dispose();
		}
	}

	public override void Destroy()
	{
		Dispose();
		base.Destroy();
	}
}
