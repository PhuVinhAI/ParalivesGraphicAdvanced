using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoReferences : MonoBehaviour
{
	public List<VideoReference> Videos;

	public static VideoReferences Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public VideoClip GetVideo(VideosRef videoReference)
	{
		if (videoReference == VideosRef.None)
		{
			return null;
		}
		foreach (VideoReference video in Videos)
		{
			if (video.VideoRef == videoReference)
			{
				return video.Clip;
			}
		}
		return null;
	}
}
