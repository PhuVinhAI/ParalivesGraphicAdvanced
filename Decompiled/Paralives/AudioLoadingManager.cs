using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class AudioLoadingManager : RequestManagerBase<AudioLoadRequest>
{
	private CancellationTokenSource _cancellationTokenSource;

	public static AudioLoadingManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		_cancellationTokenSource?.Cancel();
		_cancellationTokenSource?.Dispose();
	}

	public int CreateRequest(AssetAudio asset, bool async = true, bool streamAudio = false)
	{
		AudioLoadRequest audioLoadRequest = CreateRequest();
		audioLoadRequest.AssetData = asset;
		audioLoadRequest.Async = async;
		audioLoadRequest.StreamAudio = streamAudio;
		if (!async)
		{
			ForceRunRequest(audioLoadRequest.RequestID);
		}
		return audioLoadRequest.RequestID;
	}

	protected override void RunRequest(AudioLoadRequest request)
	{
		_cancellationTokenSource = new CancellationTokenSource();
		LoadAudioFileRoutine(request);
	}

	protected override bool IsCompleted(AudioLoadRequest request)
	{
		return request.IsDone;
	}

	public async void LoadAudioFileRoutine(AudioLoadRequest audioLoadRequest)
	{
		string filePath = audioLoadRequest.AssetData.FilePath;
		if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor)
		{
			filePath = "file://" + filePath;
		}
		UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(filePath, audioLoadRequest.AssetData.GetAudioType());
		try
		{
			if (audioLoadRequest.StreamAudio)
			{
				((DownloadHandlerAudioClip)webRequest.downloadHandler).streamAudio = true;
			}
			await webRequest.SendWebRequest();
			if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
			{
				Debug.Log(webRequest.error);
				return;
			}
			try
			{
				AudioClip content = DownloadHandlerAudioClip.GetContent(webRequest);
				content.name = audioLoadRequest.AssetData.FileNameNoExtension;
				audioLoadRequest.AssetData.SetAudioClip(content);
			}
			catch (Exception arg)
			{
				Debug.LogError($"Failed to load audio clip from file {filePath}. Exception: {arg}");
			}
		}
		catch (TaskCanceledException arg2)
		{
			Debug.Log($"Task was cancelled {arg2}");
		}
		finally
		{
			webRequest.Dispose();
		}
	}
}
