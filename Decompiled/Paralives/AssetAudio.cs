using System.IO;
using UnityEngine;

public class AssetAudio : AssetData
{
	public const string OGGFileExtension = "ogg";

	public const string MP3FileExtension = "mp3";

	public const string WAVFileExtension = "wav";

	[VisibleInInspector]
	public bool StreamAudio = true;

	private AudioClip _audioClip;

	public bool AsyncLoad { get; set; }

	public override AssetType AssetType => AssetType.Audio;

	public AudioClip AudioClip
	{
		get
		{
			if (!base.IsLoaded && !base.IsLoading)
			{
				AudioLoadingManager.Instance.CreateRequest(this, AsyncLoad, StreamAudio);
				base.IsLoading = true;
			}
			return _audioClip;
		}
	}

	public void SetAudioClip(AudioClip audioClip)
	{
		_audioClip = audioClip;
		base.IsLoaded = true;
		base.IsLoading = false;
	}

	public override void TriggerLoadProcess()
	{
		_ = AudioClip;
	}

	public AudioType GetAudioType()
	{
		base.FileExtension.ToLower();
		if (base.FileExtension == "ogg")
		{
			return AudioType.OGGVORBIS;
		}
		if (base.FileExtension == "mp3")
		{
			return AudioType.MPEG;
		}
		if (base.FileExtension == "wav")
		{
			return AudioType.WAV;
		}
		return AudioType.UNKNOWN;
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (!StreamAudio)
		{
			textWriter.WriteLine("StreamAudio:{0}", StreamAudio.ToString());
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key == "StreamAudio")
		{
			StreamAudio = bool.Parse(value.Trim());
		}
	}
}
