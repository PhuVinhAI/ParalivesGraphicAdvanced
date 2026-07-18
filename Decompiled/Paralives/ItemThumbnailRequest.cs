using UnityEngine;

public class ItemThumbnailRequest : RequestBase
{
	public delegate void ThumbnailCreated(ulong catalogItemGUID, Texture2D texture, Color[] colors);

	public delegate void SkinnedThumbnailCreated(ulong catalogItemGUID, Texture2D texture, ulong skinGUID);

	public delegate void ThumbnailCreatedIndex(Texture2D texture, int index);

	public ItemThumbnailCreationPhase CurrentPhase;

	public ulong ItemCatalogGUID;

	public ulong SkinGUID;

	public Color[] Colors;

	public Bounds ItemBounds;

	public int AlternateMeshIndex = -1;

	public ulong AlternateMeshGUID;

	public int ImageIndex;

	public bool IsWallItem;

	public bool IsCeilingItem;

	public bool ItemHasCutouts;

	public Vector3[] SizeVariants;

	public int SizeVariantIndex;

	public bool WriteThumbnailFile;

	public Texture2D ThumbnailTexture;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public event SkinnedThumbnailCreated OnSkinnedThumbnailCreated;

	public event ThumbnailCreatedIndex OnThumbnailCreatedIndex;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke(ItemCatalogGUID, ThumbnailTexture, Colors);
		this.OnThumbnailCreatedIndex?.Invoke(ThumbnailTexture, ImageIndex);
		this.OnSkinnedThumbnailCreated?.Invoke(ItemCatalogGUID, ThumbnailTexture, SkinGUID);
	}
}
