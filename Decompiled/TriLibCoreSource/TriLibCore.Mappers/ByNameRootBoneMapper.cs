using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/Root Bone/By Name Root Bone Mapper", fileName = "ByNameRootBoneMapper")]
public class ByNameRootBoneMapper : RootBoneMapper
{
	[Header("Left = Loaded GameObjects Names, Right = Names in RootBoneNames")]
	public StringComparisonMode StringComparisonMode;

	public bool CaseInsensitive = true;

	public string[] RootBoneNames = new string[3] { "Hips", "Bip01", "Pelvis" };

	public override Transform Map(AssetLoaderContext assetLoaderContext, IList<Transform> bones)
	{
		if (RootBoneNames != null)
		{
			for (int i = 0; i < RootBoneNames.Length; i++)
			{
				string right = RootBoneNames[i];
				Transform transform = FindDeepChild(bones, right);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return base.Map(assetLoaderContext, bones);
	}

	private Transform FindDeepChild(IList<Transform> transforms, string right)
	{
		for (int i = 0; i < transforms.Count; i++)
		{
			Transform transform = transforms[i];
			if (StringComparer.Matches(StringComparisonMode, CaseInsensitive, transform.name, right))
			{
				return transform;
			}
		}
		return null;
	}
}
