using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Mappers;

public class RootBoneMapper : ScriptableObject
{
	[Obsolete("Please use the second override.")]
	public virtual Transform Map(AssetLoaderContext assetLoaderContext)
	{
		return assetLoaderContext.RootGameObject.transform;
	}

	public virtual Transform Map(AssetLoaderContext assetLoaderContext, IList<Transform> bones)
	{
		return assetLoaderContext.RootGameObject.transform;
	}
}
