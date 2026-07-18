using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/LypSync/By Name Lip Sync Mapper", fileName = "ByNameLipSyncMapper")]
public class ByNameLipSyncMapper : LipSyncMapper
{
	[Header("Left = Blend-Shape Key Name, Right = Viseme Name")]
	public StringComparisonMode StringComparisonMode;

	public bool CaseInsensitive = true;

	public List<VisemeCandidate> VisemeCandidates;

	protected override int MapViseme(AssetLoaderContext assetLoaderContext, LipSyncViseme viseme, IGeometryGroup geometryGroup)
	{
		for (int i = 0; i < VisemeCandidates.Count; i++)
		{
			VisemeCandidate visemeCandidate = VisemeCandidates[i];
			if (visemeCandidate.Viseme != viseme)
			{
				continue;
			}
			for (int j = 0; j < visemeCandidate.CandidateNames.Count; j++)
			{
				string right = visemeCandidate.CandidateNames[j];
				for (int k = 0; k < geometryGroup.BlendShapeKeys.Count; k++)
				{
					IBlendShapeKey blendShapeKey = geometryGroup.BlendShapeKeys[k];
					if (StringComparer.Matches(StringComparisonMode, CaseInsensitive, blendShapeKey.Name, right))
					{
						return k;
					}
				}
			}
		}
		return -1;
	}
}
