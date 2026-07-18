using System.IO;
using UnityEngine;

namespace TriLibCore.Mappers;

public abstract class ExternalDataMapper : ScriptableObject
{
	public abstract Stream Map(AssetLoaderContext assetLoaderContext, string originalFilename, out string finalPath);
}
