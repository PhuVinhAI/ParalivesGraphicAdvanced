using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

[Serializable]
public struct ExtractTransformConstraintData : IAnimationJobData
{
	[SyncSceneToStream]
	public Transform bone;

	[SyncSceneToStream]
	public Transform OffsetReferenceBodyTarget;

	[SyncSceneToStream]
	public Transform OffsetItemTarget;

	public Vector3 position;

	public Quaternion rotation;

	public bool IsValid()
	{
		return bone != null;
	}

	public void SetDefaultValues()
	{
		bone = null;
		OffsetItemTarget = null;
		OffsetReferenceBodyTarget = null;
		position = Vector3.zero;
		rotation = Quaternion.identity;
	}
}
