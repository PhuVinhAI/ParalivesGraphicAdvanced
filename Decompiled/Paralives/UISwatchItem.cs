using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UISwatchItem : UIListItemBase
{
	public UISwatchThumbnail UISwatchThumbnailPrefab;

	public GameObject SelectedImage;

	public TooltipOpenerSimple Tooltip;

	private UISwatchList _uiSwatchList;

	private bool _userCreatedSwatch;

	private Color[] _currentColors;

	private ulong _currentPattern;

	public bool ToDelete { get; set; }

	public Swatch Swatch { get; set; }

	public bool IsEditing { get; set; }

	public bool IsDefault { get; set; }

	public SwatchColorZoneCount SwatchColorZoneCount { get; set; }

	public SwatchThumbnailType SwatchThumbnailType { get; set; }

	public void Init(UISwatchList uiSwatchList, Swatch swatch, SwatchColorZoneCount colorZoneCount, SwatchThumbnailType thumbnailType, ulong swatchGroup, bool isDefault)
	{
		Swatch = swatch;
		_uiSwatchList = uiSwatchList;
		SwatchColorZoneCount = colorZoneCount;
		SwatchThumbnailType = thumbnailType;
		_userCreatedSwatch = swatch.UserCreated;
		IsDefault = isDefault;
		Tooltip.TextToShow = "";
		AssetMod assetModByGUID = ModManager.Instance.GetAssetModByGUID(swatch.CustomModGUID);
		if (assetModByGUID == null && swatch.CustomModGUID <= ModManager.MainModGUID)
		{
			assetModByGUID = ModManager.Instance.GetAssetModByGUID(ModManager.MainModGUID);
		}
		bool fromWorkshop = false;
		bool fromLocalMod = false;
		if (assetModByGUID != null)
		{
			if (assetModByGUID.IsFromWorkshop && !SteamworksService.Instance.IsPublishedByPlayer(assetModByGUID.PublishedFileId))
			{
				fromWorkshop = true;
			}
			else if (assetModByGUID.GUID != ModManager.MainModGUID)
			{
				fromLocalMod = true;
			}
			if (swatch.CustomModGUID > 1)
			{
				Tooltip.TextToShow = assetModByGUID.ModName;
			}
		}
		UISwatchThumbnailPrefab.ShowThumbnail(thumbnailType, swatchGroup, isDefault, swatch.UserCreated, fromWorkshop, fromLocalMod);
	}

	private void Update()
	{
		Color[] colors = Swatch.GetColors();
		if (_currentColors == null || !SwatchManager.Instance.CompareColors(_currentColors, colors) || _currentPattern != Swatch.Pattern)
		{
			UISwatchThumbnailPrefab.UpdateThumbnailColors(colors, Swatch.Pattern);
			_currentColors = colors;
			_currentPattern = Swatch.Pattern;
		}
		if (base.IsMouseHovered)
		{
			if (Input.GetKeyDown(KeyCode.RightBracket) || Input.GetKeyDown(KeyCode.Keypad6))
			{
				_uiSwatchList.OnMoveSwatch(this, 1);
			}
			if (Input.GetKeyDown(KeyCode.LeftBracket) || Input.GetKeyDown(KeyCode.Keypad4))
			{
				_uiSwatchList.OnMoveSwatch(this, -1);
			}
		}
	}

	protected override void OnRightClick()
	{
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		if (_userCreatedSwatch || flag)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("General_Edit"),
				ClickAction = delegate
				{
					_uiSwatchList.OnModifySwatch(this);
				}
			});
		}
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("General_Duplicate"),
			ClickAction = delegate
			{
				_uiSwatchList.OnDuplicateSwatch(this);
			}
		});
		if (_userCreatedSwatch || flag)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("General_Delete"),
				ClickAction = delegate
				{
					_uiSwatchList.OnRemoveSwatch(this);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(_uiSwatchList.PlayerOwnerIndex).Show(GetComponent<RectTransform>(), list.ToArray());
	}

	protected override void OnHoverGained()
	{
		if (!UI.Get<UIStyleCreation>(_uiSwatchList.PlayerOwnerIndex).IsVisible)
		{
			base.OnHoverGained();
			_uiSwatchList.OnSwatchPreview(Swatch, fromHover: true);
		}
	}

	protected override void OnHoverLost()
	{
		if (!UI.Get<UIStyleCreation>(_uiSwatchList.PlayerOwnerIndex).IsVisible)
		{
			base.OnHoverLost();
			_uiSwatchList.OnSwatchPreview(null, fromHover: true);
		}
	}

	protected override void OnClick()
	{
		_uiSwatchList.OnButtonClicked(this);
		UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(_uiSwatchList.PlayerOwnerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			_uiSwatchList.OnModifySwatch(this);
		}
	}

	protected override void OnMiddleClick()
	{
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		if (_userCreatedSwatch || flag)
		{
			_uiSwatchList.OnModifySwatch(this);
		}
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(Swatch.GUID, base.OnF12SearchCompleted);
	}
}
