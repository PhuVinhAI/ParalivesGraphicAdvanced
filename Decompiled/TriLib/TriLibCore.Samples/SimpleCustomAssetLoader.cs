using System;
using System.IO;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Samples;

public class SimpleCustomAssetLoader
{
	public static AssetLoaderContext LoadModelFromByteData(byte[] data, string modelExtension, Action<IContextualizedError> onError, Action<AssetLoaderContext, float> onProgress, Action<AssetLoaderContext> onModelFullyLoad, Func<string, Stream> customDataReceivingCallback, Func<string, string> customFilenameReceivingCallback, Func<ITexture, Stream> customTextureReceivingCallback, string modelFilename = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customData = null)
	{
		if (data == null || data.Length == 0)
		{
			throw new Exception("Missing model file byte data.");
		}
		return LoadModelFromStream(new MemoryStream(data), modelExtension, onError, onProgress, onModelFullyLoad, customDataReceivingCallback, customFilenameReceivingCallback, customTextureReceivingCallback, modelFilename, wrapperGameObject, assetLoaderOptions, customData);
	}

	public static AssetLoaderContext LoadModelFromStream(Stream stream, string modelExtension, Action<IContextualizedError> onError, Action<AssetLoaderContext, float> onProgress, Action<AssetLoaderContext> onModelFullyLoad, Func<string, Stream> customDataReceivingCallback, Func<string, string> customFilenameReceivingCallback, Func<ITexture, Stream> customTextureReceivingCallback, string modelFilename = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customData = null)
	{
		if (stream == null)
		{
			throw new Exception("Missing model file byte data.");
		}
		if (string.IsNullOrWhiteSpace(modelExtension) && !string.IsNullOrWhiteSpace(modelFilename))
		{
			modelExtension = FileUtils.GetFileExtension(modelFilename);
		}
		if (string.IsNullOrWhiteSpace(modelExtension))
		{
			throw new Exception("Missing model extension parameter");
		}
		SimpleExternalDataMapper simpleExternalDataMapper = ScriptableObject.CreateInstance<SimpleExternalDataMapper>();
		simpleExternalDataMapper.Setup(customDataReceivingCallback, customFilenameReceivingCallback);
		SimpleTextureMapper simpleTextureMapper = ScriptableObject.CreateInstance<SimpleTextureMapper>();
		simpleTextureMapper.Setup(customTextureReceivingCallback);
		assetLoaderOptions = assetLoaderOptions ?? AssetLoader.CreateDefaultLoaderOptions();
		assetLoaderOptions.ExternalDataMapper = simpleExternalDataMapper;
		assetLoaderOptions.TextureMapper = simpleTextureMapper;
		return AssetLoader.LoadModelFromStream(stream, modelFilename, modelExtension, null, onModelFullyLoad, onProgress, onError, wrapperGameObject, assetLoaderOptions, customData);
	}
}
