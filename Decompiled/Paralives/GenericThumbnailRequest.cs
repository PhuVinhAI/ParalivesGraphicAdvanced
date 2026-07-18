using UnityEngine;

public class GenericThumbnailRequest : RequestBase
{
	public delegate void ThumbnailCreated(ulong inputGUID, Texture2D texture, Color[] colors);

	public GenericThumbnailCreationPhase CurrentPhase;

	public ulong InputGUID;

	public GenericThumbnailType ThumbnailType;

	public Texture2D ThumbnailTexture;

	public string OutputFolder;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke(InputGUID, ThumbnailTexture, null);
	}
}
