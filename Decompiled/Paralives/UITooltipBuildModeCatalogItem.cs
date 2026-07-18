using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipBuildModeCatalogItem : UIWindow
{
	[Header("Labels")]
	public TranslatedText LabelItemName;

	public TranslatedText LabelItemCategory;

	public TextMeshProUGUI LabelItemNameText;

	public TextMeshProUGUI LabelItemCategoryText;

	public TranslatedText LabelItemPrice;

	public TextMeshProUGUI LabelPatreonName;

	[Header("Visuals")]
	public RectTransformPlacement TooltipPlacement;

	public Image ThumbnailImage;

	public RectTransform ContentRect;

	[Header("Colors")]
	public Color PriceColorWhenEnoughMoney;

	public Color PriceColorWhenNotEnoughMoney;

	[Header("Inventory item states")]
	public ParaToggle DonatedToggle;

	public ParaToggle OfferedToggle;

	public UITooltipBuildModeCatalogData Data;

	private bool _sentThumbnailRequest;

	private string _nameKey;

	private bool _thumbnailIsNotDefaultAsset;

	public BuildModeTooltipTypes TooltipType { get; private set; }

	public void Init(RectTransform sourceRectTransform, BuildModeTooltipTypes tooltipType, UITooltipBuildModeCatalogData data)
	{
		_thumbnailIsNotDefaultAsset = false;
		TooltipPlacement.Place(sourceRectTransform);
		Show(tooltipType, data);
	}

	public void Show(Vector3 screenPosition, BuildModeTooltipTypes tooltipType, UITooltipBuildModeCatalogData data)
	{
		_thumbnailIsNotDefaultAsset = false;
		TooltipPlacement.PanelRectTransform.anchoredPosition = screenPosition;
		Show(tooltipType, data);
	}

	public void Show(BuildModeTooltipTypes tooltipType, UITooltipBuildModeCatalogData data)
	{
		TooltipType = tooltipType;
		if (!Data.Equals(data) || ThumbnailImage.sprite == null)
		{
			_sentThumbnailRequest = false;
		}
		Data = data;
		UpdateFields();
		Show();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			UpdateFields();
		}
	}

	private void UpdateFields()
	{
		LabelPatreonName.text = "";
		DonatedToggle.gameObject.SetActive(value: false);
		OfferedToggle.gameObject.SetActive(value: false);
		if (TooltipType == BuildModeTooltipTypes.BuildModeItem)
		{
			UpdateForBuildModeItem();
		}
		if (TooltipType == BuildModeTooltipTypes.LiveModeItem)
		{
			UpdateForLiveModeItem();
		}
		if (TooltipType == BuildModeTooltipTypes.InventoryItem)
		{
			UpdateForInventoryItem();
		}
		if (TooltipType == BuildModeTooltipTypes.Surface)
		{
			UpdateForSurface();
		}
		if (TooltipType == BuildModeTooltipTypes.Fence)
		{
			UpdateForFence();
		}
		if (TooltipType == BuildModeTooltipTypes.Molding)
		{
			UpdateForMolding();
		}
		if (TooltipType == BuildModeTooltipTypes.TerrainMeshItem)
		{
			UpdateForTerrainPaint();
		}
		LabelItemName.gameObject.SetActive(TranslationManager.Has(_nameKey));
	}

	private void UpdateForMolding()
	{
		_nameKey = string.Empty;
		LabelItemPrice.Key = "UITooltipBuildModeCatalogItem_PricePerMeter";
		ulong measurementUnit = Settings.Get<GeneralOptions>().MeasurementUnit;
		MeasurementUnit measurementUnitByGUID = Settings.Get<Units>().GetMeasurementUnitByGUID(measurementUnit);
		float f = Data.Molding.PricePerMeter / measurementUnitByGUID.MetricMultiplier;
		string text = TranslationManager.Get("Settings_MeasurementUnit_MeasurementName_" + measurementUnitByGUID.MeasurementName);
		f = Mathf.RoundToInt(f);
		LabelItemPrice.SetParameters(f.ToString() ?? "", text);
		LabelItemCategoryText.text = Settings.Get<BuildModeCatalogTags>().GetTagsText(Data.Molding.Tags, getLastTagOnly: true);
		LabelItemPrice.GetComponent<TextMeshProUGUI>().color = (MoneyManager.Instance.CanPurchase((int)Data.Molding.PricePerMeter) ? PriceColorWhenEnoughMoney : PriceColorWhenNotEnoughMoney);
		if (!_sentThumbnailRequest)
		{
			ClearThumbnail();
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetMoldingThumbnailPath(Data.Molding.GUID));
			if (thumbnailAtPath != null)
			{
				ThumbnailImage.sprite = thumbnailAtPath;
				_sentThumbnailRequest = true;
			}
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	private void UpdateForFence()
	{
		_nameKey = string.Empty;
		ulong measurementUnit = Settings.Get<GeneralOptions>().MeasurementUnit;
		MeasurementUnit measurementUnitByGUID = Settings.Get<Units>().GetMeasurementUnitByGUID(measurementUnit);
		float f = (float)Data.Fence.CostPerMeter / measurementUnitByGUID.MetricMultiplier;
		string text = TranslationManager.Get("Settings_MeasurementUnit_MeasurementName_" + measurementUnitByGUID.MeasurementName);
		f = Mathf.RoundToInt(f);
		LabelItemPrice.Key = "UITooltipBuildModeCatalogItem_PricePerMeter";
		LabelItemPrice.SetParameters(f.ToString() ?? "", text);
		LabelItemCategoryText.text = Settings.Get<BuildModeCatalogTags>().GetTagsText(new UlongAndGuid[1]
		{
			new UlongAndGuid
			{
				Value = Data.Fence.BuildModeCatalogTag
			}
		}, getLastTagOnly: true);
		LabelItemPrice.GetComponent<TextMeshProUGUI>().color = (MoneyManager.Instance.CanPurchase(Data.Fence.CostPerMeter) ? PriceColorWhenEnoughMoney : PriceColorWhenNotEnoughMoney);
		if (!_sentThumbnailRequest)
		{
			_sentThumbnailRequest = true;
			ClearThumbnail();
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetFenceThumbnailPath(Data.Fence.GUID));
			bool flag = SwatchManager.SwatchSettings.GetSwatchByGUID(Data.Fence.DefaultSwatch)?.HasSameColors(Data.ColorsForThumbnail) ?? false;
			if (thumbnailAtPath == null || !flag)
			{
				ThumbnailImage.enabled = false;
				FenceThumbnailManager.Instance.CreateRequest(Data.Fence.GUID, Data.ColorsForThumbnail, OnThumbnailCreated, writeFile: false);
			}
			else
			{
				ThumbnailImage.sprite = thumbnailAtPath;
			}
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	private void UpdateForSurface()
	{
		_nameKey = Data.Surface.TranslationKey;
		LabelItemName.Key = _nameKey;
		LabelItemPrice.Text.text = "";
		LabelItemCategoryText.text = Settings.Get<BuildModeCatalogTags>().GetTagsText(Data.Surface.BuildModeTags, getLastTagOnly: true);
		if (!_sentThumbnailRequest)
		{
			_sentThumbnailRequest = true;
			ClearThumbnail();
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSurfaceThumbnailPath(Data.Surface.GUID));
			bool flag = SwatchManager.SwatchSettings.GetSwatchByGUID(Data.Surface.DefaultSwatch)?.HasSameColors(Data.ColorsForThumbnail) ?? false;
			if (thumbnailAtPath == null || !flag)
			{
				ThumbnailImage.enabled = false;
				SurfaceThumbnailManager.Instance.CreateRequest(Data.Surface.GUID, OnThumbnailCreated, Data.ColorsForThumbnail, writeFile: false);
			}
			else
			{
				ThumbnailImage.sprite = thumbnailAtPath;
			}
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	private void UpdateForBuildModeItem()
	{
		int price = Data.Item.GetPrice();
		LabelItemPrice.Key = "UITooltipBuildModeCatalogItem_Price";
		LabelItemPrice.SetParameters(price.ToString());
		LabelItemPrice.GetComponent<TextMeshProUGUI>().color = (MoneyManager.Instance.CanPurchase(price) ? PriceColorWhenEnoughMoney : PriceColorWhenNotEnoughMoney);
		UpdateItemGeneric();
	}

	private void UpdateForLiveModeItem()
	{
		LabelItemPrice.Text.text = "";
		LabelPatreonName.text = "";
		if (Data.Item.CollectibleCollection != 0L)
		{
			UpdateDonationOrOffering();
		}
		else
		{
			int num = Data.Item.GetPrice();
			if (Data.ItemPrice != 0)
			{
				num = Data.ItemPrice;
			}
			int cost = num;
			if (Data.RebatePercentage != 0f)
			{
				cost = Mathf.RoundToInt((float)num - (float)num * Data.RebatePercentage);
			}
			string text = TranslationManager.Get("UITooltipBuildModeCatalogItem_Price", cost.ToString());
			Color color = (MoneyManager.Instance.CanPurchase(cost) ? PriceColorWhenEnoughMoney : PriceColorWhenNotEnoughMoney);
			LabelItemPrice.GetComponent<TextMeshProUGUI>().color = color;
			if (Data.RebatePercentage != 0f)
			{
				string text2 = TranslationManager.Get("UITooltipBuildModeCatalogItem_Free");
				string text3 = TranslationManager.Get("UITooltipBuildModeCatalogItem_PercentageOff", (Data.RebatePercentage * 100f).ToString());
				string text4 = TranslationManager.Get("UITooltipBuildModeCatalogItem_Price", num.ToString());
				LabelItemPrice.Text.text = ("<color=#" + ColorUtility.ToHtmlStringRGB(color) + "><b>" + text + "</b></color> <color=grey><s>" + text4 + "</s></color> <color=black>(" + ((Data.RebatePercentage == 1f) ? text2 : text3) + ")</color>").Replace("$", "<sprite name=\"Money\" tint=1>");
			}
			else
			{
				LabelItemPrice.Key = "UITooltipBuildModeCatalogItem_Price";
				LabelItemPrice.SetParameters(num.ToString());
			}
		}
		UpdateItemGeneric();
	}

	private void UpdateForInventoryItem()
	{
		LabelItemPrice.Text.text = "";
		UpdateDonationOrOffering();
		UpdateItemGeneric();
	}

	private void UpdateDonationOrOffering()
	{
		if (Data.Item.CollectibleCollection != 0)
		{
			DonatedToggle.gameObject.SetActive(value: true);
			DonatedToggle.IsOn = DonationsManager.Instance.IsItemDonatedToMuseum(Data.Item.GUID);
		}
		bool flag = DonationsManager.Instance.IsItemInCommunityBundle(Data.Item.GUID, Data.ItemSkinGUID, Data.ItemPrice);
		if (flag)
		{
			OfferedToggle.gameObject.SetActive(flag);
			OfferedToggle.IsOn = DonationsManager.Instance.WasItemOfferedToBundle(Data.Item.GUID, Data.ItemSkinGUID, Data.ItemPrice);
		}
	}

	private void UpdateItemGeneric()
	{
		_nameKey = ItemManager.Instance.GetSkinnedDisplayName(Data.Item, Data.ItemSkinGUID);
		LabelItemName.Key = _nameKey;
		LabelItemCategoryText.text = Settings.Get<BuildModeCatalogTags>().GetTagsText(Data.Item.Tag, getLastTagOnly: true);
		LabelPatreonName.text = Data.Item.PatreonName;
		if (_sentThumbnailRequest)
		{
			return;
		}
		_sentThumbnailRequest = true;
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(Data.Item.GUID));
		Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(Data.Item.DefaultSwatch);
		if (swatch == null && Data.Item.SwatchGroup != 0L)
		{
			swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(Data.Item.SwatchGroup);
		}
		if (Data.ColorsForThumbnail == null)
		{
			if (swatch != null)
			{
				Data.ColorsForThumbnail = swatch.GetColors();
			}
			else
			{
				Data.ColorsForThumbnail = SwatchManager.Instance.GetNullColors();
			}
		}
		bool flag = !Data.Item.HasSwatches || (swatch?.HasSameColors(Data.ColorsForThumbnail) ?? false);
		if (Data.ItemSkinGUID != 0L)
		{
			ThumbnailImage.enabled = false;
			ItemThumbnailManager.Instance.CreateRequest(Data.Item.GUID, Data.ItemSkinGUID, OnThumbnailCreated, writeFile: false);
		}
		else if (thumbnailAtPath == null || !flag)
		{
			ThumbnailImage.enabled = false;
			ItemThumbnailManager.Instance.CreateRequest(Data.Item.GUID, OnThumbnailCreated, Data.ColorsForThumbnail, 0, writeFile: false);
		}
		else
		{
			ClearThumbnail();
			ThumbnailImage.sprite = thumbnailAtPath;
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	private void UpdateForTerrainPaint()
	{
		Terrain3DMeshItem terrainMeshItem = Data.TerrainMeshItem;
		_nameKey = "TerrainPaint_" + terrainMeshItem.DisplayName;
		LabelItemName.Key = _nameKey;
		ulong[] buildModeCatalogueTags = base.PlayerOwner.Player.BuildModeCatalogueTags;
		if (buildModeCatalogueTags.Length >= 2)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(buildModeCatalogueTags[1]);
			if (tagByGUID != null)
			{
				LabelItemCategoryText.text = TranslationManager.Get("ItemTag_" + tagByGUID.DisplayName);
			}
		}
		LabelItemPrice.Text.text = "";
		LabelItemPrice.GetComponent<TextMeshProUGUI>().color = PriceColorWhenEnoughMoney;
		if (!_sentThumbnailRequest)
		{
			_sentThumbnailRequest = true;
			ClearThumbnail();
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetTerrainPaintThumbnailPath(terrainMeshItem.UniqueByteIdentifier));
			if (thumbnailAtPath == null)
			{
				ThumbnailImage.sprite = null;
			}
			else
			{
				ThumbnailImage.sprite = thumbnailAtPath;
			}
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, Color[] colors = null)
	{
		ClearThumbnail();
		ThumbnailImage.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		_thumbnailIsNotDefaultAsset = true;
		ThumbnailImage.enabled = true;
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, ulong skinGUID)
	{
		ClearThumbnail();
		ThumbnailImage.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		_thumbnailIsNotDefaultAsset = true;
		ThumbnailImage.enabled = true;
	}

	private void ClearThumbnail()
	{
		if (_thumbnailIsNotDefaultAsset && !(ThumbnailImage.sprite == null))
		{
			if (ThumbnailImage.sprite.texture != null)
			{
				Object.Destroy(ThumbnailImage.sprite.texture);
			}
			Object.Destroy(ThumbnailImage.sprite);
		}
	}
}
