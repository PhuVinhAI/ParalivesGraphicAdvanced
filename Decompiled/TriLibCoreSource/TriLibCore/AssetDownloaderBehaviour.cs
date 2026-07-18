using System;
using System.Collections;
using System.IO;
using TriLibCore.General;
using TriLibCore.Utils;
using UnityEngine;
using UnityEngine.Networking;

namespace TriLibCore;

public class AssetDownloaderBehaviour : MonoBehaviour
{
	private UnityWebRequest _unityWebRequest;

	private Action<AssetLoaderContext, float> _onProgress;

	private AssetLoaderContext _assetLoaderContext;

	public IEnumerator DownloadAsset(UnityWebRequest unityWebRequest, Action<AssetLoaderContext> onLoad, Action<AssetLoaderContext> onMaterialsLoad, Action<AssetLoaderContext, float> onProgress, GameObject wrapperGameObject, Action<IContextualizedError> onError, AssetLoaderOptions assetLoaderOptions, object customContextData, string fileExtension, bool? isZipFile = null)
	{
		_unityWebRequest = unityWebRequest;
		_onProgress = onProgress;
		yield return unityWebRequest.SendWebRequest();
		try
		{
			if (unityWebRequest.responseCode >= 400)
			{
				throw new Exception($"UnityWebRequest error:{unityWebRequest.error}, code:{unityWebRequest.responseCode}");
			}
			MemoryStream stream = new MemoryStream(_unityWebRequest.downloadHandler.data);
			UriLoadCustomContextData customContextData2 = new UriLoadCustomContextData
			{
				UnityWebRequest = _unityWebRequest,
				CustomData = customContextData
			};
			string responseHeader = unityWebRequest.GetResponseHeader("Content-Type");
			if (responseHeader != null && !isZipFile.HasValue)
			{
				isZipFile = responseHeader.Contains("application/zip") || responseHeader.Contains("application/x-zip-compressed") || responseHeader.Contains("multipart/x-zip");
			}
			if (isZipFile != true && string.IsNullOrWhiteSpace(fileExtension))
			{
				fileExtension = FileUtils.GetFileExtension(unityWebRequest.url);
			}
			if (isZipFile == true)
			{
				_assetLoaderContext = AssetLoaderZip.LoadModelFromZipStream(stream, onLoad, onMaterialsLoad, delegate(AssetLoaderContext assetLoaderContext, float progress)
				{
					onProgress?.Invoke(assetLoaderContext, 0.5f + progress * 0.5f);
				}, onError, wrapperGameObject, assetLoaderOptions, customContextData2, fileExtension);
			}
			else
			{
				_assetLoaderContext = AssetLoader.LoadModelFromStream(stream, null, fileExtension, onLoad, onMaterialsLoad, delegate(AssetLoaderContext assetLoaderContext, float progress)
				{
					onProgress?.Invoke(assetLoaderContext, 0.5f + progress * 0.5f);
				}, onError, wrapperGameObject, assetLoaderOptions, customContextData2);
			}
		}
		catch (Exception ex)
		{
			if (onError == null)
			{
				throw;
			}
			IContextualizedError contextualizedError = ex as IContextualizedError;
			onError(contextualizedError ?? new ContextualizedError<AssetLoaderContext>(ex, null));
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		_onProgress?.Invoke(_assetLoaderContext, _unityWebRequest.downloadProgress * 0.5f);
	}
}
