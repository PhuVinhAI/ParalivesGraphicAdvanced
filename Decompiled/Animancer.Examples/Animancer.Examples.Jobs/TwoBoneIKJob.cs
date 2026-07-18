using UnityEngine;
using UnityEngine.Animations;

namespace Animancer.Examples.Jobs;

public struct TwoBoneIKJob : IAnimationJob
{
	public TransformSceneHandle effector;

	public TransformStreamHandle top;

	public TransformStreamHandle mid;

	public TransformStreamHandle low;

	public void Setup(Animator animator, Transform topX, Transform midX, Transform lowX, Transform effectorX)
	{
		top = animator.BindStreamTransform(topX);
		mid = animator.BindStreamTransform(midX);
		low = animator.BindStreamTransform(lowX);
		effector = animator.BindSceneTransform(effectorX);
	}

	public void ProcessRootMotion(AnimationStream stream)
	{
	}

	public void ProcessAnimation(AnimationStream stream)
	{
		Solve(stream, top, mid, low, effector);
	}

	private static float TriangleAngle(float aLen, Vector3 v1, Vector3 v2)
	{
		float magnitude = v1.magnitude;
		float magnitude2 = v2.magnitude;
		return Mathf.Acos(Mathf.Clamp((magnitude * magnitude + magnitude2 * magnitude2 - aLen * aLen) / (magnitude * magnitude2) / 2f, -1f, 1f));
	}

	private static void Solve(AnimationStream stream, TransformStreamHandle topHandle, TransformStreamHandle midHandle, TransformStreamHandle lowHandle, TransformSceneHandle effectorHandle)
	{
		Quaternion rotation = topHandle.GetRotation(stream);
		Quaternion rotation2 = midHandle.GetRotation(stream);
		Quaternion rotation3 = effectorHandle.GetRotation(stream);
		Vector3 position = topHandle.GetPosition(stream);
		Vector3 position2 = midHandle.GetPosition(stream);
		Vector3 position3 = lowHandle.GetPosition(stream);
		Vector3 position4 = effectorHandle.GetPosition(stream);
		Vector3 vector = position2 - position;
		Vector3 vector2 = position3 - position2;
		Vector3 vector3 = position3 - position;
		Vector3 toDirection = position4 - position;
		float num = TriangleAngle(vector3.magnitude, vector, vector2);
		float num2 = TriangleAngle(toDirection.magnitude, vector, vector2);
		float angle = (num - num2) * 57.29578f;
		Vector3 normalized = Vector3.Cross(vector, vector2).normalized;
		Quaternion rotation4 = Quaternion.AngleAxis(angle, normalized) * rotation2;
		midHandle.SetRotation(stream, rotation4);
		vector3 = lowHandle.GetPosition(stream) - position;
		Quaternion quaternion = Quaternion.FromToRotation(vector3, toDirection);
		topHandle.SetRotation(stream, quaternion * rotation);
		lowHandle.SetRotation(stream, rotation3);
	}
}
