using System;
using UnityEngine;

namespace TriLibCore.General;

[Serializable]
public struct BoneMapping(HumanBodyBones humanBone, HumanLimit humanLimit, string[] boneNames)
{
	public HumanBodyBones HumanBone = humanBone;

	public HumanLimit HumanLimit = humanLimit;

	public string[] BoneNames = boneNames;
}
