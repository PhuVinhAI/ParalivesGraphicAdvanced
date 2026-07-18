using System;
using UnityEngine;
using UnityEngine.Networking;

namespace TriLibCore;

public class AssetDownloader
{
	public enum HttpRequestMethod
	{
		Get,
		Post,
		Put,
		Delete,
		Head
	}

	public static UnityWebRequest CreateWebRequest(string uri, HttpRequestMethod httpRequestMethod = HttpRequestMethod.Get, string data = null, int timeout = 2000)
	{
		UnityWebRequest unityWebRequest = httpRequestMethod switch
		{
			HttpRequestMethod.Post => UnityWebRequest.Post(uri, data), 
			HttpRequestMethod.Put => UnityWebRequest.Put(uri, data), 
			HttpRequestMethod.Delete => UnityWebRequest.Delete(uri + "?" + data), 
			HttpRequestMethod.Head => UnityWebRequest.Head(uri + "?" + data), 
			_ => UnityWebRequest.Get(uri + "?" + data), 
		};
		unityWebRequest.timeout = timeout;
		return unityWebRequest;
	}

	public static Coroutine LoadModelFromUri(UnityWebRequest unityWebRequest, Action<AssetLoaderContext> onLoad, Action<AssetLoaderContext> onMaterialsLoad, Action<AssetLoaderContext, float> onProgress, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, string fileExtension = null, bool? isZipFile = null, bool haltTask = false)
	{
		AssetDownloaderBehaviour assetDownloaderBehaviour = new GameObject("Asset Downloader").AddComponent<AssetDownloaderBehaviour>();
		return assetDownloaderBehaviour.StartCoroutine(assetDownloaderBehaviour.DownloadAsset(unityWebRequest, onLoad, onMaterialsLoad, onProgress, wrapperGameObject, onError, assetLoaderOptions, customContextData, fileExtension, isZipFile));
	}
}
