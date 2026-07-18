using Unity.Mathematics;
using UnityEngine;

public class SurfaceThumbnailRequest : RequestBase
{
	public delegate void ThumbnailCreated(ulong catalogItemGUID, Texture2D texture, Color[] colors);

	public SurfaceThumbnailCreationPhase CurrentPhase;

	public ulong SurfaceGUID;

	public Color[] Colors;

	public SurfaceThumbnailType ThumbnailType;

	public int2 ThumbnailSize;

	public Texture2D ThumbnailTexture;

	public bool WriteThumbnailFile;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke(SurfaceGUID, ThumbnailTexture, Colors);
	}
}
