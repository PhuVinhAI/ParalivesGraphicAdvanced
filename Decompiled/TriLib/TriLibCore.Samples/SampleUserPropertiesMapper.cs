using System;
using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore.Samples;

public class SampleUserPropertiesMapper : UserPropertiesMapper
{
	public Action<GameObject, string, object> OnUserDataProcessed;

	public override void OnProcessUserData(AssetLoaderContext assetLoaderContext, GameObject gameObject, string propertyName, object propertyValue)
	{
		if (OnUserDataProcessed != null)
		{
			OnUserDataProcessed(gameObject, propertyName, propertyValue);
		}
	}
}
