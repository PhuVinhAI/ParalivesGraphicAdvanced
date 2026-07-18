using Setting;
using UnityEngine;

public class UISelectedAlternateMeshButton : UISelectedElement
{
	public delegate void UISelectedAlternateMeshButtonChanged(int index, ulong meshSelected, int playerIndex);

	public delegate void UISelectedAlternateMeshButtonHovered(int index, ulong meshSelected, int playerIndex);

	public delegate void UISelectedAlternateMeshButtonUnhovered(int index, ulong meshSelected, int playerIndex);

	private CatalogueItem _catalogueItem;

	private int _playerIndex;

	private int _meshIndex;

	private ulong _selectedMesh;

	private UIGenericImageSelectionItemData[] _imageItems;

	private bool _blockUnhover;

	public event UISelectedAlternateMeshButtonChanged OnUISelectedAlternateMeshButtonChanged;

	public event UISelectedAlternateMeshButtonHovered OnUISelectedAlternateMeshButtonHovered;

	public event UISelectedAlternateMeshButtonUnhovered OnUISelectedAlternateMeshButtonUnhovered;

	public UISelectedAlternateMeshButton(UISelectedAlternateMeshButtonChanged alternateMeshChanged, UISelectedAlternateMeshButtonHovered alternateMeshHovered, UISelectedAlternateMeshButtonUnhovered alternateMeshUnhovered, CatalogueItem catalogueItem, int meshId, int playerIndex, ulong selectedMesh)
	{
		_selectedMesh = selectedMesh;
		_catalogueItem = catalogueItem;
		_meshIndex = meshId;
		_playerIndex = playerIndex;
		OnUISelectedAlternateMeshButtonChanged += alternateMeshChanged;
		OnUISelectedAlternateMeshButtonHovered += alternateMeshHovered;
		OnUISelectedAlternateMeshButtonUnhovered += alternateMeshUnhovered;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedAlternateMeshButtonChanged != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		ItemAlternateMesh[] alternateMeshes = _catalogueItem.GetPartForIndex(_meshIndex).GetAlternateMeshes();
		_imageItems = new UIGenericImageSelectionItemData[alternateMeshes.Length];
		for (int i = 0; i < _imageItems.Length; i++)
		{
			ItemAlternateMesh itemAlternateMesh = alternateMeshes[i];
			ItemThumbnailManager.Instance.CreateRequest(_catalogueItem.GUID, ThumbnailGenerated, null, _meshIndex, itemAlternateMesh.MeshGUID, i);
			_imageItems[i] = new UIGenericImageSelectionItemData
			{
				GUID = itemAlternateMesh.MeshGUID
			};
		}
	}

	public void ThumbnailGenerated(Texture2D texture, int index)
	{
		_imageItems[index].Sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		int num = -1;
		for (int i = 0; i < _imageItems.Length; i++)
		{
			if (_imageItems[i].Sprite == null)
			{
				return;
			}
			if (_imageItems[i].GUID == _selectedMesh)
			{
				num = i;
			}
		}
		ulong audioCatalogueSecondaryOpen = Settings.Get<Audio>().General.AudioCatalogueSecondaryOpen;
		ulong audioCatalogueSecondaryClose = Settings.Get<Audio>().General.AudioCatalogueSecondaryClose;
		UIGenericImageSelection uIGenericImageSelection = UI.Get<UIGenericImageSelection>(_playerIndex);
		UIGenericImageSelectionItemData[] imageItems = _imageItems;
		RectTransform buttonRect = ButtonRect;
		UIGenericImageSelection.UserSelectedImage userSelectedImageCallback = OnAlternateMeshChosen;
		int selectedImageIndex = num;
		UIGenericImageSelection.UserHoveredImage userHoveredImageCallback = OnAlternateMeshHover;
		UIGenericImageSelection.UserUnhoveredImage userUnhoveredImageCallback = OnAlternateMeshUnhover;
		uIGenericImageSelection.Show("UIGenericImageSelection_SelectAnItemAlternateMesh", imageItems, buttonRect, userSelectedImageCallback, hideOnSelect: false, selectedImageIndex, useAutoRectTransformPlacement: true, audioCatalogueSecondaryClose, audioCatalogueSecondaryOpen, userHoveredImageCallback, userUnhoveredImageCallback);
	}

	private void OnAlternateMeshHover(UIGenericImageSelectionItemData itemData)
	{
		this.OnUISelectedAlternateMeshButtonHovered?.Invoke(_meshIndex, itemData.GUID, _playerIndex);
	}

	private void OnAlternateMeshUnhover()
	{
		if (_blockUnhover)
		{
			_blockUnhover = false;
		}
		else
		{
			this.OnUISelectedAlternateMeshButtonUnhovered?.Invoke(_meshIndex, _selectedMesh, _playerIndex);
		}
	}

	private void OnAlternateMeshChosen(UIGenericImageSelectionItemData itemData)
	{
		this.OnUISelectedAlternateMeshButtonChanged?.Invoke(_meshIndex, itemData.GUID, _playerIndex);
		_blockUnhover = true;
	}
}
