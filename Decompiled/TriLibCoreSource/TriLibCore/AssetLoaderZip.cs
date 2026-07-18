using System;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using TriLibCore.General;
using TriLibCore.Mappers;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public static class AssetLoaderZip
{
	private const int ZipBufferSize = 4096;

	private static void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		ZipLoadCustomContextData customData = CustomDataHelper.GetCustomData<ZipLoadCustomContextData>(assetLoaderContext.CustomData);
		if (customData != null)
		{
			if (customData.Stream != null)
			{
				customData.Stream.Close();
			}
			if (customData.OnMaterialsLoad != null)
			{
				customData.OnMaterialsLoad(assetLoaderContext);
			}
		}
	}

	private static void OnError(IContextualizedError contextualizedError)
	{
		if (!(contextualizedError?.GetContext() is AssetLoaderContext assetLoaderContext))
		{
			return;
		}
		ZipLoadCustomContextData customData = CustomDataHelper.GetCustomData<ZipLoadCustomContextData>(assetLoaderContext.CustomData);
		if (customData != null)
		{
			if (customData.Stream != null)
			{
				customData.Stream.Close();
			}
			if (customData.OnError != null)
			{
				customData.OnError(contextualizedError);
			}
		}
	}

	public static AssetLoaderContext LoadModelFromZipFile(string path, Action<AssetLoaderContext> onLoad, Action<AssetLoaderContext> onMaterialsLoad, Action<AssetLoaderContext, float> onProgress, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, string fileExtension = null, bool haltTask = false)
	{
		Stream stream = null;
		ZipFile zipFile;
		return AssetLoader.LoadModelFromStream(SetupZipModelLoading(onError, ref stream, path, ref assetLoaderOptions, ref fileExtension, out zipFile), path, fileExtension, onLoad, OnMaterialsLoad, onProgress, OnError, wrapperGameObject, assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(new ZipLoadCustomContextData
		{
			ZipFile = zipFile,
			Stream = stream,
			CustomData = customContextData,
			OnError = onError,
			OnMaterialsLoad = onMaterialsLoad
		}), haltTask);
	}

	public static AssetLoaderContext LoadModelFromZipStream(Stream stream, Action<AssetLoaderContext> onLoad, Action<AssetLoaderContext> onMaterialsLoad, Action<AssetLoaderContext, float> onProgress, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, string fileExtension = null, bool haltTask = false, string modelFilename = null)
	{
		ZipFile zipFile;
		return AssetLoader.LoadModelFromStream(SetupZipModelLoading(onError, ref stream, null, ref assetLoaderOptions, ref fileExtension, out zipFile), modelFilename, fileExtension, onLoad, OnMaterialsLoad, onProgress, OnError, wrapperGameObject, assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(new ZipLoadCustomContextData
		{
			ZipFile = zipFile,
			Stream = stream,
			CustomData = customContextData,
			OnError = onError,
			OnMaterialsLoad = onMaterialsLoad
		}), haltTask);
	}

	public static AssetLoaderContext LoadModelFromZipFileNoThread(string path, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, string fileExtension = null)
	{
		Stream stream = null;
		ZipFile zipFile;
		AssetLoaderContext result = AssetLoader.LoadModelFromStreamNoThread(SetupZipModelLoading(onError, ref stream, path, ref assetLoaderOptions, ref fileExtension, out zipFile), path, fileExtension, OnError, wrapperGameObject, assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(new ZipLoadCustomContextData
		{
			ZipFile = zipFile,
			CustomData = customContextData,
			OnError = onError
		}));
		stream.Close();
		return result;
	}

	public static AssetLoaderContext LoadModelFromZipStreamNoThread(Stream stream, Action<IContextualizedError> onError, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, string fileExtension = null)
	{
		ZipFile zipFile;
		AssetLoaderContext result = AssetLoader.LoadModelFromStreamNoThread(SetupZipModelLoading(onError, ref stream, null, ref assetLoaderOptions, ref fileExtension, out zipFile), null, fileExtension, OnError, wrapperGameObject, assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(new ZipLoadCustomContextData
		{
			ZipFile = zipFile,
			CustomData = customContextData,
			OnError = onError
		}));
		stream.Close();
		return result;
	}

	private static Stream SetupZipModelLoading(Action<IContextualizedError> onError, ref Stream stream, string path, ref AssetLoaderOptions assetLoaderOptions, ref string fileExtension, out ZipFile zipFile)
	{
		if (assetLoaderOptions == null)
		{
			assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		}
		assetLoaderOptions.TextureMapper = ScriptableObject.CreateInstance<ZipFileTextureMapper>();
		assetLoaderOptions.ExternalDataMapper = ScriptableObject.CreateInstance<ZipFileExternalDataMapper>();
		if (stream == null)
		{
			stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		IList<string> extensions = Readers.Extensions;
		zipFile = new ZipFile(stream);
		Stream stream2 = null;
		foreach (ZipEntry item in zipFile)
		{
			if (item.IsFile)
			{
				string fileExtension2 = FileUtils.GetFileExtension(item.Name, includeDot: false);
				if (fileExtension != null && fileExtension2 == fileExtension)
				{
					stream2 = ZipFileEntryToStream(out fileExtension, item, zipFile);
				}
				else if (extensions.Contains(fileExtension2))
				{
					stream2 = ZipFileEntryToStream(out fileExtension, item, zipFile);
					break;
				}
			}
		}
		if (stream2 == null)
		{
			Exception ex = new Exception("Unable to find a suitable model on the Zip file. Please inform a valid model file extension.");
			if (onError == null)
			{
				throw ex;
			}
			onError(new ContextualizedError<string>(ex, "Error"));
		}
		return stream2;
	}

	public static Stream ZipFileEntryToStream(out string fileExtension, ZipEntry zipEntry, ZipFile zipFile)
	{
		byte[] buffer = new byte[4096];
		Stream inputStream = zipFile.GetInputStream(zipEntry);
		MemoryStream memoryStream = new MemoryStream(4096);
		StreamUtils.Copy(inputStream, memoryStream, buffer);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		inputStream.Close();
		fileExtension = FileUtils.GetFileExtension(zipEntry.Name, includeDot: false);
		return memoryStream;
	}
}
