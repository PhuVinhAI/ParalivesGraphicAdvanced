using System.Collections.Generic;
using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Mappers;

public class HumanoidAvatarMapper : ScriptableObject
{
	private const float MaxBoneDirectionError = 0.999f;

	private static readonly IDictionary<string, Vector3> BoneReferenceUp = new Dictionary<string, Vector3>
	{
		{
			"Hips",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Spine",
			new Vector3(0f, 1f, 0.1f)
		},
		{
			"Chest",
			new Vector3(0f, 1f, -0.1f)
		},
		{
			"Neck",
			new Vector3(0f, 1f, 0.1f)
		},
		{
			"LeftShoulder",
			new Vector3(-1f, -0.1f, -0.1f)
		},
		{
			"LeftUpperArm",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"LeftLowerArm",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"RightShoulder",
			new Vector3(1f, -0.1f, -0.1f)
		},
		{
			"RightUpperArm",
			new Vector3(1f, 0f, 0f)
		},
		{
			"RightLowerArm",
			new Vector3(1f, 0f, 0f)
		},
		{
			"LeftUpperLeg",
			new Vector3(0f, -1f, 0f)
		},
		{
			"LeftLowerLeg",
			new Vector3(0f, -1f, 0f)
		},
		{
			"LeftFoot",
			new Vector3(0f, -0.4f, 0.9f)
		},
		{
			"RightUpperLeg",
			new Vector3(0f, -1f, 0f)
		},
		{
			"RightLowerLeg",
			new Vector3(0f, -1f, 0f)
		},
		{
			"RightFoot",
			new Vector3(0f, -0.4f, 0.9f)
		},
		{
			"LeftHand",
			new Vector3(-1f, 0f, 0.2f)
		},
		{
			"Left Thumb Proximal",
			new Vector3(-0.6f, -0.4f, 0.6f)
		},
		{
			"Left Thumb Intermediate",
			new Vector3(-0.7f, -0.4f, 0.6f)
		},
		{
			"Left Index Proximal",
			new Vector3(-1f, 0f, 0.2f)
		},
		{
			"Left Index Intermediate",
			new Vector3(-1f, -0.1f, 0.1f)
		},
		{
			"Left Middle Proximal",
			new Vector3(-1f, 0f, 0.1f)
		},
		{
			"Left Middle Intermediate",
			new Vector3(-1f, -0.1f, 0f)
		},
		{
			"Left Ring Proximal",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"Left Ring Intermediate",
			new Vector3(-1f, -0.1f, 0f)
		},
		{
			"Left Little Proximal",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"Left Little Intermediate",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"RightHand",
			new Vector3(1f, 0f, 0.2f)
		},
		{
			"Right Thumb Proximal",
			new Vector3(0.6f, -0.4f, 0.6f)
		},
		{
			"Right Thumb Intermediate",
			new Vector3(0.7f, -0.4f, 0.6f)
		},
		{
			"Right Index Proximal",
			new Vector3(1f, 0f, 0.2f)
		},
		{
			"Right Index Intermediate",
			new Vector3(1f, -0.1f, 0.1f)
		},
		{
			"Right Middle Proximal",
			new Vector3(1f, 0f, 0.1f)
		},
		{
			"Right Middle Intermediate",
			new Vector3(1f, -0.1f, 0f)
		},
		{
			"Right Ring Proximal",
			new Vector3(1f, 0f, 0f)
		},
		{
			"Right Ring Intermediate",
			new Vector3(1f, -0.1f, 0f)
		},
		{
			"Right Little Proximal",
			new Vector3(1f, 0f, 0f)
		},
		{
			"Right Little Intermediate",
			new Vector3(1f, 0f, 0f)
		}
	};

	private static readonly IDictionary<string, Vector3> BoneReferenceRight = new Dictionary<string, Vector3>
	{
		{
			"Hips",
			new Vector3(1f, 0f, 0f)
		},
		{
			"Spine",
			new Vector3(1f, 0f, 0f)
		},
		{
			"Chest",
			new Vector3(1f, 0f, 0f)
		},
		{
			"Neck",
			new Vector3(1f, 0f, 0f)
		},
		{
			"LeftShoulder",
			new Vector3(-0.1f, 1f, 0.2f)
		},
		{
			"LeftUpperArm",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"LeftLowerArm",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"RightShoulder",
			new Vector3(-0.1f, -1f, -0.2f)
		},
		{
			"RightUpperArm",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"RightLowerArm",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"LeftUpperLeg",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"LeftLowerLeg",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"LeftFoot",
			new Vector3(-0.3f, 0f, 0f)
		},
		{
			"RightUpperLeg",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"RightLowerLeg",
			new Vector3(-1f, 0f, 0f)
		},
		{
			"RightFoot",
			new Vector3(-0.3f, 0f, 0f)
		},
		{
			"LeftHand",
			new Vector3(0.1f, 1f, 0.2f)
		},
		{
			"Left Thumb Proximal",
			new Vector3(-0.3f, 0.6f, 0.1f)
		},
		{
			"Left Thumb Intermediate",
			new Vector3(-0.3f, 0.7f, 0.1f)
		},
		{
			"Left Index Proximal",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Left Index Intermediate",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Left Middle Proximal",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Left Middle Intermediate",
			new Vector3(-0.1f, 1f, 0.2f)
		},
		{
			"Left Ring Proximal",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Left Ring Intermediate",
			new Vector3(-0.1f, 1f, 0.2f)
		},
		{
			"Left Little Proximal",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"Left Little Intermediate",
			new Vector3(0f, 1f, 0.2f)
		},
		{
			"RightHand",
			new Vector3(0.1f, -1f, -0.2f)
		},
		{
			"Right Thumb Proximal",
			new Vector3(-0.3f, -0.6f, -0.1f)
		},
		{
			"Right Thumb Intermediate",
			new Vector3(-0.3f, -0.7f, -0.1f)
		},
		{
			"Right Index Proximal",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"Right Index Intermediate",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"Right Middle Proximal",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"Right Middle Intermediate",
			new Vector3(-0.1f, -1f, -0.2f)
		},
		{
			"Right Ring Proximal",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"Right Ring Intermediate",
			new Vector3(-0.1f, -1f, -0.2f)
		},
		{
			"Right Little Proximal",
			new Vector3(0f, -1f, -0.2f)
		},
		{
			"Right Little Intermediate",
			new Vector3(0f, -1f, -0.2f)
		}
	};

	private static void SampleBindPose(AssetLoaderContext assetLoaderContext)
	{
		SkinnedMeshRenderer[] componentsInChildren = assetLoaderContext.RootGameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			Matrix4x4 localToWorldMatrix = skinnedMeshRenderer.transform.localToWorldMatrix;
			Dictionary<Transform, Transform> dictionary = new Dictionary<Transform, Transform>(skinnedMeshRenderer.bones.Length);
			for (int j = 0; j < skinnedMeshRenderer.bones.Length; j++)
			{
				Transform transform = skinnedMeshRenderer.bones[j];
				dictionary[transform] = transform.parent;
				transform.SetParent(null, worldPositionStays: true);
			}
			for (int k = 0; k < skinnedMeshRenderer.bones.Length; k++)
			{
				Transform transform2 = skinnedMeshRenderer.bones[k];
				Matrix4x4 matrix4x = localToWorldMatrix * skinnedMeshRenderer.sharedMesh.bindposes[k].inverse;
				Vector3 lhs = new Vector3(matrix4x.m00, matrix4x.m10, matrix4x.m20);
				Vector3 vector = new Vector3(matrix4x.m01, matrix4x.m11, matrix4x.m21);
				Vector3 vector2 = new Vector3(matrix4x.m02, matrix4x.m12, matrix4x.m22);
				Vector3 vector3 = new Vector3(matrix4x.m03, matrix4x.m13, matrix4x.m23);
				transform2.position = vector3 * (Mathf.Abs(transform2.lossyScale.z) / vector2.magnitude);
				transform2.rotation = ((Vector3.Dot(Vector3.Cross(lhs, vector), vector2) >= 0f) ? Quaternion.LookRotation(vector2, vector) : Quaternion.LookRotation(-vector2, -vector));
			}
			for (int l = 0; l < skinnedMeshRenderer.bones.Length; l++)
			{
				Transform transform3 = skinnedMeshRenderer.bones[l];
				transform3.SetParent(dictionary[transform3], worldPositionStays: true);
			}
		}
	}

	private void EnforceTPose(AssetLoaderContext assetLoaderContext, Dictionary<BoneMapping, Transform> mapping)
	{
		Quaternion? quaternion = null;
		Transform transform = FindMappedBone("Head", mapping);
		if (transform != null)
		{
			quaternion = transform.rotation;
		}
		Vector3 referenceForward = GetReferenceForward("Hips", "Spine", "LeftUpperArm", "RightUpperArm", mapping);
		EnforceBoneTPose("Spine", "Chest", mapping, referenceForward);
		EnforceBoneTPose("Chest", "Neck", mapping, referenceForward);
		EnforceBoneTPose("Neck", "Head", mapping, referenceForward);
		if (transform != null)
		{
			transform.rotation = quaternion.Value;
		}
		Transform transform2 = FindMappedBone("LeftFoot", mapping);
		Quaternion rotation = transform2.rotation;
		EnforceBoneTPose("LeftUpperLeg", "LeftLowerLeg", mapping, referenceForward);
		EnforceBoneTPose("LeftLowerLeg", "LeftFoot", mapping, referenceForward);
		transform2.rotation = rotation;
		Transform transform3 = FindMappedBone("RightFoot", mapping);
		Quaternion rotation2 = transform3.rotation;
		EnforceBoneTPose("RightUpperLeg", "RightLowerLeg", mapping, referenceForward);
		EnforceBoneTPose("RightLowerLeg", "RightFoot", mapping, referenceForward);
		transform3.rotation = rotation2;
		EnforceBoneTPose("LeftUpperArm", "LeftLowerArm", mapping, null);
		EnforceBoneTPose("LeftLowerArm", "LeftHand", mapping, null);
		EnforceBoneTPose("RightUpperArm", "RightLowerArm", mapping, null);
		EnforceBoneTPose("RightLowerArm", "RightHand", mapping, null);
		EnforceBoneTPose("LeftHand", "Left Middle Proximal", mapping, null);
		EnforceBoneTPose("Left Thumb Proximal", "Left Thumb Intermediate", mapping, null);
		EnforceBoneTPose("Left Thumb Intermediate", "Left Thumb Distal", mapping, null);
		EnforceBoneTPose("Left Index Proximal", "Left Index Intermediate", mapping, null);
		EnforceBoneTPose("Left Index Intermediate", "Left Index Distal", mapping, null);
		EnforceBoneTPose("Left Middle Proximal", "Left Middle Intermediate", mapping, null);
		EnforceBoneTPose("Left Middle Intermediate", "Left Middle Distal", mapping, null);
		EnforceBoneTPose("Left Ring Proximal", "Left Ring Intermediate", mapping, null);
		EnforceBoneTPose("Left Ring Intermediate", "Left Ring Distal", mapping, null);
		EnforceBoneTPose("Left Little Proximal", "Left Little Intermediate", mapping, null);
		EnforceBoneTPose("Left Little Intermediate", "Left Little Distal", mapping, null);
		EnforceBoneTPose("RightHand", "Right Middle Proximal", mapping, null);
		EnforceBoneTPose("Right Thumb Proximal", "Right Thumb Intermediate", mapping, null);
		EnforceBoneTPose("Right Thumb Intermediate", "Right Thumb Distal", mapping, null);
		EnforceBoneTPose("Right Index Proximal", "Right Index Intermediate", mapping, null);
		EnforceBoneTPose("Right Index Intermediate", "Right Index Distal", mapping, null);
		EnforceBoneTPose("Right Middle Proximal", "Right Middle Intermediate", mapping, null);
		EnforceBoneTPose("Right Middle Intermediate", "Right Middle Distal", mapping, null);
		EnforceBoneTPose("Right Ring Proximal", "Right Ring Intermediate", mapping, null);
		EnforceBoneTPose("Right Ring Intermediate", "Right Ring Distal", mapping, null);
		EnforceBoneTPose("Right Little Proximal", "Right Little Intermediate", mapping, null);
		EnforceBoneTPose("Right Little Intermediate", "Right Little Distal", mapping, null);
		AdjustHips(assetLoaderContext, referenceForward, Vector3.forward, mapping);
	}

	private static void AdjustHips(AssetLoaderContext assetLoaderContext, Vector3 reference, Vector3 final, Dictionary<BoneMapping, Transform> mapping)
	{
		Transform transform = FindMappedBone("Hips", mapping);
		reference.y = 0f;
		reference.Normalize();
		float angle = Vector3.Angle(reference, final);
		transform.transform.rotation = Quaternion.AngleAxis(angle, Vector3.up) * transform.transform.rotation;
	}

	private static Vector3 GetReferenceForward(string upA, string upB, string rightA, string rightB, Dictionary<BoneMapping, Transform> mapping)
	{
		Transform parentTransform = FindMappedBone(upA, mapping);
		Transform transform = FindMappedBone(upB, mapping);
		Transform parentTransform2 = FindMappedBone(rightA, mapping);
		Transform transform2 = FindMappedBone(rightB, mapping);
		return Vector3.Cross(rhs: GetChildBoneDirection(parentTransform, transform), lhs: GetChildBoneDirection(parentTransform2, transform2));
	}

	private static void EnforceBoneTPose(string parentBoneName, string boneName, Dictionary<BoneMapping, Transform> mapping, Vector3? referenceForward)
	{
		Transform transform = FindMappedBone(parentBoneName, mapping);
		Transform transform2 = FindMappedBone(boneName, mapping);
		if (transform == null || transform2 == null)
		{
			return;
		}
		Vector3 vector = BoneReferenceUp[parentBoneName];
		Vector3 vector2 = BoneReferenceRight[parentBoneName];
		Vector3 childBoneDirection = GetChildBoneDirection(transform, transform2);
		if (Vector3.Dot(childBoneDirection, vector) < 0.999f)
		{
			Quaternion quaternion = Quaternion.FromToRotation(childBoneDirection, vector);
			transform.rotation = quaternion * transform.rotation;
		}
		if (referenceForward.HasValue)
		{
			childBoneDirection = GetChildBoneDirection(transform, transform2);
			Vector3 vector3 = Vector3.Cross(childBoneDirection, referenceForward.Value);
			if (Vector3.Dot(vector3, vector2) < 0.999f)
			{
				Quaternion quaternion2 = Quaternion.FromToRotation(vector3, vector2);
				transform.rotation = quaternion2 * transform.rotation;
			}
		}
	}

	private static Transform FindMappedBone(string boneName, Dictionary<BoneMapping, Transform> mapping)
	{
		foreach (KeyValuePair<BoneMapping, Transform> item in mapping)
		{
			if (HumanTrait.BoneName[(int)item.Key.HumanBone] == boneName)
			{
				return item.Value;
			}
		}
		return null;
	}

	private static Vector3 GetChildBoneDirection(Transform parentTransform, Transform transform)
	{
		return (transform.position - parentTransform.position).normalized;
	}

	public void PostSetup(AssetLoaderContext assetLoaderContext, Dictionary<BoneMapping, Transform> mapping)
	{
		if (assetLoaderContext.RootGameObject != null)
		{
			if (assetLoaderContext.Options.SampleBindPose)
			{
				SampleBindPose(assetLoaderContext);
			}
			if (assetLoaderContext.Options.EnforceTPose)
			{
				EnforceTPose(assetLoaderContext, mapping);
			}
		}
	}

	public virtual Dictionary<BoneMapping, Transform> Map(AssetLoaderContext assetLoaderContext)
	{
		return null;
	}
}
