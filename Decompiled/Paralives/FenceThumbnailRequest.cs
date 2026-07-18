using UnityEngine;

public class FenceThumbnailRequest : RequestBase
{
	public delegate void ThumbnailCreated(ulong fenceGUID, Texture2D texture, Color[] colors);

	public FenceThumbnailRequestPhase CurrentPhase;

	public ulong FenceGUID;

	public Color[] Colors;

	public bool WriteThumbnailFile;

	public Texture2D ThumbnailTexture;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke(FenceGUID, ThumbnailTexture, Colors);
	}
}
