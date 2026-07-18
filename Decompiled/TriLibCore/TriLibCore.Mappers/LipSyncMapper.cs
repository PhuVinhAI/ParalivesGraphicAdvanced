using TriLibCore.General;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Mappers;

public class LipSyncMapper : ScriptableObject
{
	public const int VisemeCount = 14;

	public virtual bool Map(AssetLoaderContext assetLoaderContext, IGeometryGroup geometryGroup, out int[] output)
	{
		if (geometryGroup.BlendShapeKeys == null)
		{
			output = null;
			return false;
		}
		bool result = false;
		output = new int[14];
		for (int i = 0; i < 14; i++)
		{
			int num = MapViseme(assetLoaderContext, (LipSyncViseme)i, geometryGroup);
			if (num > -1)
			{
				output[i] = num;
				result = true;
			}
			else
			{
				output[i] = -1;
			}
		}
		return result;
	}

	protected virtual int MapViseme(AssetLoaderContext assetLoaderContext, LipSyncViseme viseme, IGeometryGroup geometryGroup)
	{
		return -1;
	}
}
