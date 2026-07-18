using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;

namespace Animancer.Examples.Jobs;

public struct DampingJob : IAnimationJob
{
	public TransformStreamHandle rootHandle;

	public NativeArray<TransformStreamHandle> jointHandles;

	public NativeArray<Vector3> localPositions;

	public NativeArray<Quaternion> localRotations;

	public NativeArray<Vector3> positions;

	public NativeArray<Vector3> velocities;

	public void ProcessRootMotion(AnimationStream stream)
	{
	}

	public void ProcessAnimation(AnimationStream stream)
	{
		if (jointHandles.Length >= 2)
		{
			ComputeDampedPositions(stream);
			ComputeJointLocalRotations(stream);
		}
	}

	private void ComputeDampedPositions(AnimationStream stream)
	{
		Vector3 position = rootHandle.GetPosition(stream);
		Quaternion rotation = rootHandle.GetRotation(stream);
		Vector3 vector = position + rotation * localPositions[0];
		Quaternion quaternion = rotation * localRotations[0];
		positions[0] = vector;
		for (int i = 1; i < jointHandles.Length; i++)
		{
			Vector3 target = vector + quaternion * localPositions[i];
			Vector3 currentVelocity = velocities[i];
			target = Vector3.SmoothDamp(positions[i], target, ref currentVelocity, 0.15f, float.PositiveInfinity, stream.deltaTime);
			target = vector + (target - vector).normalized * localPositions[i].magnitude;
			velocities[i] = currentVelocity;
			positions[i] = target;
			vector = target;
			quaternion *= localRotations[i];
		}
	}

	private void ComputeJointLocalRotations(AnimationStream stream)
	{
		Quaternion quaternion = rootHandle.GetRotation(stream);
		for (int i = 0; i < jointHandles.Length - 1; i++)
		{
			Quaternion quaternion2 = quaternion * localRotations[i];
			Vector3 normalized = (quaternion2 * localPositions[i + 1]).normalized;
			Vector3 normalized2 = (positions[i + 1] - positions[i]).normalized;
			quaternion2 = Quaternion.FromToRotation(normalized, normalized2) * quaternion2;
			Quaternion rotation = Quaternion.Inverse(quaternion) * quaternion2;
			jointHandles[i].SetLocalRotation(stream, rotation);
			quaternion = quaternion2;
		}
	}
}
