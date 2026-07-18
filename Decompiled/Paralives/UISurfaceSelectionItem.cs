using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UISurfaceSelectionItem : UIListItemBase
{
	public RawImage Image;

	public GameObject SelectedImage;

	private ulong _surfaceGUID;

	private UIStyleCreation _styleCreation;

	private int _waitFrames = 2;

	public Texture2D Texture { get; set; }

	public Color Color { get; set; }

	public void Init(UIStyleCreation styleCreation, ulong surfaceGUID, Color color, ulong textureGUID, string name, bool selected)
	{
		_styleCreation = styleCreation;
		_surfaceGUID = surfaceGUID;
		if (!Image.rectTransform.IsFullyVisibleFrom(styleCreation.PlayerOwner.HybridCamera.UICamera) || _waitFrames-- > 0)
		{
			SurfaceThumbnailManager.Instance.RemovePendingRequest(surfaceGUID);
			return;
		}
		_waitFrames = 0;
		if (surfaceGUID != 0L && (Texture == null || color != Color))
		{
			SurfaceThumbnailManager.Instance.CreateGenericRequest(surfaceGUID, color, OnThumbnailCreated);
		}
		if (surfaceGUID == 0L)
		{
			Image.texture = AssetManager.Instance.GetSprite(Settings.Get<UIIcons>().DeleteWallGUID).texture;
		}
		if (TryGetComponent<TooltipOpenerSimple>(out var component))
		{
			component.TextToShow = name;
		}
		SelectedImage.SetActive(selected);
	}

	protected override void OnClick()
	{
		_styleCreation.ChangeSurfaceOnItem(this, _surfaceGUID);
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, Color[] colors)
	{
		if (Texture != null)
		{
			Object.Destroy(Texture);
		}
		Color = colors[0];
		Texture = texture;
		Image.texture = texture;
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_surfaceGUID, "Surfaces");
	}
}
