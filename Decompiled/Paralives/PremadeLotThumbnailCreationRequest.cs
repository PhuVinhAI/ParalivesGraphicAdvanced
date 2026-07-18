using UnityEngine;

public class PremadeLotThumbnailCreationRequest : RequestBase
{
	public delegate void ThumbnailCreated();

	public LotThumbnailCreationPhase CurrentPhase;

	public ulong LotAssetGUID;

	public bool WriteOnDisk;

	public Texture2D ThumbnailTexture;

	public float TimeToWait;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke();
	}
}
