using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Animations.Rigging;

public struct ExtractTransformConstraintJob : IWeightedAnimationJob, IAnimationJob
{
	public ReadWriteTransformHandle bone;

	public TransformSceneHandle OffsetReferenceBodyTarget;

	public TransformSceneHandle OffsetItemTarget;

	public Vector3Property position;

	public Vector4Property rotation;

	public FloatProperty jobWeight { get; set; }

	public void ProcessAnimation(AnimationStream stream)
	{
		AnimationRuntimeUtils.PassThrough(stream, bone);
		Vector3 vector = OffsetItemTarget.GetPosition(stream) - OffsetReferenceBodyTarget.GetPosition(stream);
		Vector3 value = bone.GetPosition(stream) + vector;
		Quaternion quaternion = bone.GetRotation(stream);
		position.Set(stream, value);
		rotation.Set(stream, new Vector4(quaternion.x, quaternion.y, quaternion.z, quaternion.w));
	}

	public void ProcessRootMotion(AnimationStream stream)
	{
	}
}
