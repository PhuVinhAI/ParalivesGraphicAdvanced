using System.Collections.Generic;
using TriLibCore.Extensions;
using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/Humanoid/By Name Humanoid Avatar Mapper", fileName = "ByNameHumanoidAvatarMapper")]
public class ByNameHumanoidAvatarMapper : HumanoidAvatarMapper
{
	[Header("Left = Loaded GameObjects Names, Right = Names in BonesMapping.BoneNames")]
	public StringComparisonMode stringComparisonMode;

	public bool CaseInsensitive = true;

	public List<BoneMapping> BonesMapping;

	public override Dictionary<BoneMapping, Transform> Map(AssetLoaderContext assetLoaderContext)
	{
		Dictionary<BoneMapping, Transform> dictionary = new Dictionary<BoneMapping, Transform>();
		for (int i = 0; i < BonesMapping.Count; i++)
		{
			BoneMapping key = BonesMapping[i];
			if (key.BoneNames == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < key.BoneNames.Length; j++)
			{
				string right = key.BoneNames[j];
				Transform transform = assetLoaderContext.RootGameObject.transform.FindDeepChild(right, stringComparisonMode, CaseInsensitive);
				if (!(transform == null) && assetLoaderContext.Models[transform.gameObject].IsBone)
				{
					dictionary.Add(key, transform);
					flag = true;
					break;
				}
			}
			if (!flag && !IsBoneOptional(key.HumanBone))
			{
				if (assetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.LogWarning($"Could not find bone '{key.HumanBone}'");
				}
				dictionary.Clear();
				return dictionary;
			}
		}
		return dictionary;
	}

	private static bool IsBoneOptional(HumanBodyBones humanBodyBones)
	{
		return !HumanTrait.RequiredBone((int)humanBodyBones);
	}

	public void AddMapping(HumanBodyBones humanBodyBones, TriLibCore.General.HumanLimit humanLimit, params string[] boneNames)
	{
		if (BonesMapping == null)
		{
			BonesMapping = new List<BoneMapping>();
		}
		BonesMapping.Add(new BoneMapping(humanBodyBones, humanLimit, boneNames));
	}
}
