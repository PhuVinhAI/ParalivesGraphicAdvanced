using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Animations.Rigging;

public class ExtractTransformConstraintJobBinder : AnimationJobBinder<ExtractTransformConstraintJob, ExtractTransformConstraintData>
{
	public override ExtractTransformConstraintJob Create(Animator animator, ref ExtractTransformConstraintData data, Component component)
	{
		return new ExtractTransformConstraintJob
		{
			bone = ReadWriteTransformHandle.Bind(animator, data.bone),
			OffsetReferenceBodyTarget = animator.BindSceneTransform(data.OffsetReferenceBodyTarget),
			OffsetItemTarget = animator.BindSceneTransform(data.OffsetItemTarget),
			position = Vector3Property.Bind(animator, component, "m_Data.position"),
			rotation = Vector4Property.Bind(animator, component, "m_Data.rotation")
		};
	}

	public override void Destroy(ExtractTransformConstraintJob job)
	{
	}
}
