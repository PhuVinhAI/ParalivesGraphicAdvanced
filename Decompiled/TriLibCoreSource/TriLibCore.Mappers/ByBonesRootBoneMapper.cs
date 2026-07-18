using System.Collections.Generic;
using TriLibCore.Extensions;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/Root Bone/By Bones Root Bone Mapper", fileName = "ByBonesRootBoneMapper")]
public class ByBonesRootBoneMapper : RootBoneMapper
{
	public override Transform Map(AssetLoaderContext assetLoaderContext, IList<Transform> bones)
	{
		Transform result = null;
		int num = 0;
		for (int i = 0; i < bones.Count; i++)
		{
			Transform transform = bones[i];
			int num2 = transform.CountChild();
			if (num2 >= num)
			{
				num = num2;
				result = transform;
			}
		}
		return result;
	}
}
