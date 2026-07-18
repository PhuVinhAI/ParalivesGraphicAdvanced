using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[InspectorComponentHeader(true, "https://paralives.wiki.gg/wiki/Creating_a_Basic_Furniture_Item")]
public class Items : SettingBase
{
	[Header("Items")]
	public CatalogueItem[] AllItems;

	[Header("Settings")]
	public string DefaultPrefabPath = "Environments/Items/Prefabs";

	public string ModPrefabPath = "Prefabs";

	[AssetInspector(AssetType.SavedGame)]
	public ulong DefaultModEditorSavedGame;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong ItemAddedToInventoryNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong ItemPurchaseNotification;

	[Header("Global Properties")]
	public float AbsoluteMinimumScale = 0.3f;

	[Header("Special Items")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong LotMovingObject;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong SingleFoodGenericItem;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong GroupFoodGenericItem;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong RestaurantFoodItem;

	[Header("Thumbnails")]
	[Tooltip("Generate all equipment thumbnails, even if they already exist.")]
	[IgnoreGenerateSettingAPI]
	public Action ActionGenerateAllThumbnails;

	[Tooltip("Generate only new inexistent thumbnails")]
	[IgnoreGenerateSettingAPI]
	public Action ActionGenerateNewThumbnails;

	[Header("Patreon")]
	[Tooltip("Import patreon item names")]
	[IgnoreGenerateSettingAPI]
	public Action ActionImportPatreonNames;

	private Dictionary<ulong, CatalogueItem> _dictionary = new Dictionary<ulong, CatalogueItem>();

	private int _collectionItems = -1;

	public override void Start()
	{
		RefreshDictionary();
		SetThumbnailActions();
		SetImportAction();
		_collectionItems = -1;
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
		_collectionItems = -1;
	}

	private void RefreshDictionary()
	{
		_dictionary.Clear();
		for (int i = 0; i < AllItems.Length; i++)
		{
			if (!_dictionary.ContainsKey(AllItems[i].GUID))
			{
				_dictionary.Add(AllItems[i].GUID, AllItems[i]);
			}
		}
	}

	public CatalogueItem GetItemByGUID(ulong guid)
	{
		if (_dictionary.ContainsKey(guid))
		{
			return _dictionary[guid];
		}
		return null;
	}

	public (CatalogueItem item, int index) GetItemAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < AllItems.Length; i++)
		{
			if (AllItems[i].GUID == GUID)
			{
				return (item: AllItems[i], index: i);
			}
		}
		return (item: null, index: -1);
	}

	private void SetThumbnailActions()
	{
		ActionGenerateAllThumbnails = delegate
		{
			GenerateAllThumbnails(force: true);
		};
		ActionGenerateNewThumbnails = delegate
		{
			GenerateAllThumbnails(force: false);
		};
	}

	private void GenerateAllThumbnails(bool force)
	{
		int totalThumbnails = 0;
		int currentThumbnails = 0;
		CatalogueItem[] allItems = AllItems;
		ThumbnailManager instance = ThumbnailManager.Instance;
		_ = ItemManager.Instance;
		CatalogueItem[] array = allItems;
		foreach (CatalogueItem catalogueItem in array)
		{
			if (force || !instance.ThumbnailExistAtPath(ThumbnailManager.GetItemThumbnailPath(catalogueItem.GUID)))
			{
				totalThumbnails++;
			}
		}
		array = allItems;
		foreach (CatalogueItem catalogueItem2 in array)
		{
			Color[] colorsForObject = SwatchManager.Instance.GetColorsForObject(catalogueItem2.SwatchGroup, catalogueItem2.DefaultSwatch);
			if ((force || !instance.ThumbnailExistAtPath(ThumbnailManager.GetItemThumbnailPath(catalogueItem2.GUID))) && ItemThumbnailManager.Instance.CreateRequest(catalogueItem2.GUID, ThumbnailsPlus, colorsForObject) == null)
			{
				ErrorPlus();
			}
		}
		void ErrorPlus()
		{
			totalThumbnails--;
			Debug.Log(currentThumbnails + "/" + totalThumbnails + " thumbnails regenerated");
		}
		void ThumbnailsPlus(ulong catalogItemGUID, Texture2D texture, Color[] colors)
		{
			currentThumbnails++;
			Debug.Log(currentThumbnails + "/" + totalThumbnails + " thumbnails regenerated");
		}
	}

	public void SetImportAction()
	{
		ActionImportPatreonNames = delegate
		{
			UI.Get<UIFileSelection>().Show(delegate(string filePath)
			{
				for (int i = 0; i < AllItems.Length; i++)
				{
					ulong gUID = AllItems[i].GUID;
					Settings.ItemsSetterAPI.AllItems_GetArrayElement(i, gUID).SetPatreonName("");
				}
				int num = 0;
				foreach (string item2 in File.ReadLines(filePath))
				{
					if (num == 0)
					{
						num++;
					}
					else
					{
						try
						{
							string[] array = item2.Split('\t');
							if (array.Length >= 3)
							{
								string text = array[2];
								if (text != null && text.Trim().Length != 0)
								{
									ulong num2 = ulong.Parse(array[1], CultureInfo.InvariantCulture);
									int item = GetItemAndIndexByGUID(num2).index;
									if (item != -1)
									{
										Settings.ItemsSetterAPI.AllItems_GetArrayElement(item, num2).SetPatreonName(text);
									}
								}
							}
							else
							{
								Debug.LogError("Imported line " + item2 + " has " + array.Length + " elements (expected 3)");
							}
						}
						catch (Exception ex)
						{
							Debug.Log("Could not import line:" + Environment.NewLine + item2 + Environment.NewLine + ex.Message);
						}
					}
				}
				num++;
			}, "Select the Patreon Item Names 'Valid Emails Final' TSV");
		};
	}

	public int GetNumberOfCollectionItems()
	{
		if (_collectionItems != -1)
		{
			return _collectionItems;
		}
		_collectionItems = 0;
		CatalogueItem[] allItems = AllItems;
		for (int i = 0; i < allItems.Length; i++)
		{
			if (allItems[i].CollectibleCollection != 0L)
			{
				_collectionItems++;
			}
		}
		return _collectionItems;
	}
}
