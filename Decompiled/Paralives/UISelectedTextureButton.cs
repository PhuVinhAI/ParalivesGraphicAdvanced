using System.Collections.Generic;
using System.IO;
using Setting;
using UnityEngine;

public class UISelectedTextureButton : UISelectedElement
{
	public delegate void UISelectedTextureButtonChanged(ulong pictureGUID, ulong textureSelected, int playerIndex);

	public delegate void UISelectedTexturePreviewed(ulong pictureGUID, int playerIndex);

	private int _playerIndex;

	private ulong _pictureGUID;

	private ulong _selectedTexture;

	private ulong _previewTexture;

	public event UISelectedTextureButtonChanged OnUISelectedTextureChanged;

	public event UISelectedTexturePreviewed OnUISelectedTexturePreviewed;

	public UISelectedTextureButton(UISelectedTextureButtonChanged textureChangedDelegate, UISelectedTexturePreviewed texturePreviewedDelegate, ulong pictureGUID, int playerIndex, ulong selectedTexture)
	{
		_selectedTexture = selectedTexture;
		_pictureGUID = pictureGUID;
		_playerIndex = playerIndex;
		OnUISelectedTextureChanged += textureChangedDelegate;
		OnUISelectedTexturePreviewed += texturePreviewedDelegate;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedTextureChanged != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		List<FramePicture> pictures = Settings.Get<FramePictures>().Pictures;
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetTexture>(ModManager.Instance.LocalMod.GUID);
		UIGenericImageSelectionItemData[] array = new UIGenericImageSelectionItemData[pictures.Count + assetsOfTypeInPackage.Item2];
		int selectedImageIndex = 0;
		for (int i = 0; i < pictures.Count; i++)
		{
			ulong textureGUID = pictures[i].TextureGUID;
			if (AssetManager.Instance.GetAsset(textureGUID) == null)
			{
				FramePicture framePicture = pictures[i];
				Debug.LogError($"Picture named {framePicture.DisplayName} has texture with GUID {textureGUID} not found.");
				array[i] = new UIGenericImageSelectionItemData
				{
					Sprite = null,
					GUID = textureGUID
				};
			}
			else
			{
				array[i] = new UIGenericImageSelectionItemData
				{
					Sprite = AssetManager.Instance.GetAsset(textureGUID).ThumbnailSprite,
					GUID = textureGUID
				};
			}
			if (textureGUID == _selectedTexture)
			{
				selectedImageIndex = i;
			}
		}
		for (int j = 0; j < assetsOfTypeInPackage.Item2; j++)
		{
			AssetTexture assetTexture = assetsOfTypeInPackage.Item1[j] as AssetTexture;
			array[j + pictures.Count] = new UIGenericImageSelectionItemData
			{
				Sprite = assetTexture.ThumbnailSprite,
				GUID = assetTexture.GUID
			};
			if (assetTexture.GUID == _selectedTexture)
			{
				selectedImageIndex = j + pictures.Count;
			}
		}
		UI.Get<UIGenericImageSelection>(playerIndex).Show("UIGenericImageSelection_SelectAPicture", array, ButtonRect, OnTextureChosen, hideOnSelect: true, selectedImageIndex, useAutoRectTransformPlacement: false, 0uL, 0uL, OnTexturePreview, OnTexturePreviewRemove);
		UI.Get<UIGenericImageSelection>(playerIndex).AllowAddImage(OnTextureImported);
	}

	private void OnTextureImported(string path)
	{
		string text = path.Substring(path.LastIndexOf(Path.DirectorySeparatorChar) + 1);
		if (!Directory.Exists(ModManager.Instance.GetModFolderPath(ModManager.Instance.LocalMod.GUID) + "/FramePictures/"))
		{
			Directory.CreateDirectory(ModManager.Instance.GetModFolderPath(ModManager.Instance.LocalMod.GUID) + "/FramePictures/");
		}
		AssetTexture assetTexture = AssetManager.Instance.CopyAsset(path, ModManager.Instance.GetModFolderPath(ModManager.Instance.LocalMod.GUID) + "/FramePictures/" + text, 0uL) as AssetTexture;
		assetTexture.Reimport();
		assetTexture.ParentPackageAssetGUID = ModManager.Instance.LocalMod.GUID;
		assetTexture.TriggerLoadProcess();
		_selectedTexture = assetTexture.GUID;
		Texture2D texture = assetTexture.Texture;
		int num = Settings.Get<FramePictures>().MaximumThumbnailDimensions.x;
		int num2 = Settings.Get<FramePictures>().MaximumThumbnailDimensions.y;
		if (texture.width > num || texture.height > num2)
		{
			if (texture.width > texture.height)
			{
				num2 = (int)((float)texture.height / ((float)texture.width / (float)Settings.Get<FramePictures>().MaximumThumbnailDimensions.x));
			}
			else
			{
				num = (int)((float)texture.width / ((float)texture.height / (float)Settings.Get<FramePictures>().MaximumThumbnailDimensions.y));
			}
			Texture2D texture2 = ImageService.Resize(texture, num, num2);
			AssetManager.Instance.GetAsset(assetTexture.GUID).SaveThumbnailTexture(texture2);
		}
		else
		{
			AssetManager.Instance.GetAsset(assetTexture.GUID).SaveThumbnailTexture(texture);
		}
		OnTextureChosen(new UIGenericImageSelectionItemData
		{
			GUID = assetTexture.GUID
		});
		ElementInteraction(_playerIndex);
		UI.Get<UISelected>(_playerIndex).ClearObject();
	}

	private void OnTextureChosen(UIGenericImageSelectionItemData itemData)
	{
		this.OnUISelectedTextureChanged?.Invoke(_pictureGUID, itemData.GUID, _playerIndex);
		UI.Get<UISelected>(_playerIndex).ClearObject();
		_previewTexture = 0uL;
	}

	private void OnTexturePreview(UIGenericImageSelectionItemData itemData)
	{
		this.OnUISelectedTexturePreviewed?.Invoke(itemData.GUID, _playerIndex);
		_previewTexture = itemData.GUID;
	}

	private void OnTexturePreviewRemove()
	{
		if (_previewTexture != 0L)
		{
			this.OnUISelectedTexturePreviewed?.Invoke(0uL, _playerIndex);
			_previewTexture = 0uL;
		}
	}
}
