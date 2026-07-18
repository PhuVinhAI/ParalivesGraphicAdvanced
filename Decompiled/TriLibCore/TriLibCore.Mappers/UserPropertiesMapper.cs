using UnityEngine;

namespace TriLibCore.Mappers;

public class UserPropertiesMapper : ScriptableObject
{
	public virtual void OnProcessUserData(AssetLoaderContext assetLoaderContext, GameObject gameObject, string propertyName, object propertyValue)
	{
	}
}
