using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateSelectedItemUI : ParaSystemBase
{
	public delegate void UISelectedPictureFitToggled(ulong pictureGUID, int playerIndex);

	public override void UpdateForPlayer(Player player)
	{
		PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (player.ItemSelected == null)
		{
			return;
		}
		ItemObjectRoot selectedItem = player.ItemSelected;
		bool alreadySelected = player.AlreadySelected;
		ulong catalogueGUID = selectedItem.CatalogueGUID;
		UISelected uiSelected = UI.Get<UISelected>(player.PlayerIndex);
		if (!uiSelected.IsDifferentObject(selectedItem.gameObject))
		{
			return;
		}
		if (!alreadySelected ^ (player.ItemInPlacementPreviousFrame != null && player.ItemInPlacementPreviousFrame.Item == player.ItemSelected))
		{
			Settings.Get<Audio>().BuildMode.AudioSelectItem.Play();
		}
		bool canFlip = selectedItem.ItemIsFlippable.x || selectedItem.ItemIsFlippable.y || selectedItem.ItemIsFlippable.z;
		if (selectedItem.Colors == null || selectedItem.Colors.Length == 0)
		{
			selectedItem.Colors = SwatchManager.Instance.GetNullColors();
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
		Swatch swatch = SwatchManager.Instance.GetSwatchByColor(selectedItem.Colors, itemByGUID.SwatchGroup);
		if (swatch == null)
		{
			swatch = SwatchManager.Instance.BuildTemporarySwatch(itemByGUID.SwatchGroup, selectedItem.Colors);
		}
		List<ItemTextInstance> itemTextInstances = GetItemTextInstances(selectedItem);
		List<ItemMeshInstance> meshes = GetMeshes(selectedItem);
		List<ItemPictureInstance> pictures = GetPictures(selectedItem);
		ulong[] defaultSurfaces = selectedItem.GetDefaultSurfaces();
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		if (!selectedItem.IsLotMovementItem)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UISelected_TooltipAdvancedTransformTool"),
				IsOn = (WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID) != null),
				ClickAction = delegate
				{
					SystemManager.Instance.RegisterMessage(new MessageToggleItemAdvancedWidget
					{
						PlayerIndex = player.PlayerIndex
					});
					uiSelected.ClearObject();
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UISelected_AddToInventory"),
				ClickAction = delegate
				{
					AssetLotDataItem item = ItemManager.Instance.RootToAsset(selectedItem);
					InventoryManager.Instance.AddToInventory(item);
					int num = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
					SystemManager.Instance.RegisterMessage(new MessageDeleteItem
					{
						PlayerIndex = player.PlayerIndex,
						ItemToDelete = selectedItem,
						GiveMoney = false,
						UndoRedoActionId = num,
						PlayAudio = false
					});
					UndoRedoManager.Instance.AddAction(new AddToInventoryAction
					{
						Item = item,
						ActionID = num
					}, player.PlayerIndex);
					uiSelected.ClearObject();
					Settings.Get<Audio>().BuildMode.AudioItemAddToInventory.Play();
				}
			});
			if (Settings.Get<LotImpostors>().ShowManualOverrideEdit)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = TranslationManager.Get("UISelected_AlwaysStandaloneInImpostor"),
					IsOn = selectedItem.AlwaysShownOnImpostor,
					ClickAction = delegate
					{
						selectedItem.AlwaysShownOnImpostor = !selectedItem.AlwaysShownOnImpostor;
						uiSelected.ClearObject();
					}
				});
			}
		}
		uiSelected.SetupItemsButtons(selectedItem.gameObject, player.PlayerIndex, canFlip, selectedItem.CenterToWallThickness, isLight: false, selectedItem.IsLotMovementItem, itemTextInstances.ToArray(), swatch, selectedItem.Colors, selectedItem.SurfaceOverrides, defaultSurfaces, itemByGUID, meshes.ToArray(), pictures.ToArray(), OnFlipClicked, OnFlipWallClicked, OnTextChanged, OnSwatchChanged, OnPreviewSwatchChange, OnDeleteClicked, OnDuplicateClicked, OnMoveClicked, OnAlternateMeshChanged, OnAlternateMeshHovered, OnAlternateMeshUnhovered, OnPictureChanged, OnPicturePreviewChanged, OnPictureFitChanged, OnPaddingChanged, OnPaddingFinishedChanges, OnSkinChanged, OnConfirmMoveLot, OnCancelMoveLot, list, OnDefaultSwatchChanged, OnColorZoneNameChange, OnSwatchGroupChange, OnSwatchThumbnailChange, OnChangeFastTravelDestination);
	}

	private List<ItemTextInstance> GetItemTextInstances(ItemObjectRoot item)
	{
		if (item.ItemTexts.Count == 0)
		{
			return new List<ItemTextInstance>();
		}
		List<ItemTextInstance> list = new List<ItemTextInstance>();
		foreach (ItemObjectText child in item.GetChildren<ItemObjectText>())
		{
			if (!child.Item.IsRepeated())
			{
				list.Add(new ItemTextInstance
				{
					GUID = child.Item.GUID,
					Editable = child.IsEditableByUser,
					Text = item.ItemTexts[child.Item.GUID].Value
				});
			}
		}
		return list;
	}

	private List<ItemMeshInstance> GetMeshes(ItemObjectRoot item)
	{
		if (item.MeshReferences.Count == 0)
		{
			return new List<ItemMeshInstance>();
		}
		List<ItemMeshInstance> list = new List<ItemMeshInstance>();
		foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
		{
			if (!child.Item.IsRepeated())
			{
				list.Add(new ItemMeshInstance
				{
					GUID = child.Item.GUID,
					MeshIndex = child.MeshIndex,
					MeshAssetGUID = item.MeshReferences[child.Item.GUID].AssetMesh,
					CanUnlock = child.CanUnlock,
					HasPadding = child.HasUserPadding,
					PaddingMin = child.PaddingMin,
					PaddingMax = child.PaddingMax,
					CurrentPadding = item.MeshReferences[child.Item.GUID].CurrentPadding
				});
			}
		}
		list.Sort((ItemMeshInstance a, ItemMeshInstance b) => a.MeshIndex.CompareTo(b.MeshIndex));
		return list;
	}

	private List<ItemPictureInstance> GetPictures(ItemObjectRoot item)
	{
		if (item.ItemPictures.Count == 0)
		{
			return new List<ItemPictureInstance>();
		}
		List<ItemPictureInstance> list = new List<ItemPictureInstance>();
		foreach (ItemObjectPicture child in item.GetChildren<ItemObjectPicture>())
		{
			if (!child.Item.IsRepeated())
			{
				list.Add(new ItemPictureInstance
				{
					GUID = child.Item.GUID,
					IsFitted = item.ItemPictures[child.Item.GUID].IsFitted,
					TextureGUID = item.ItemPictures[child.Item.GUID].AssetPicture,
					IsRoot = child.Item.IsRoot(),
					CanFit = !child.CannotFit
				});
			}
		}
		return list;
	}

	private void OnPaddingFinishedChanges(ulong meshGUID, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageFinishItemPadding
		{
			MeshGUID = meshGUID,
			PlayerIndex = playerIndex
		});
	}

	private void OnPaddingChanged(ulong meshGUID, float3 newPadding, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPadding
		{
			MeshGUID = meshGUID,
			NewPadding = newPadding,
			PlayerIndex = playerIndex
		});
	}

	private void OnPictureFitChanged(ulong pictureGUID, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPictureFit
		{
			PictureGUID = pictureGUID,
			PlayerIndex = playerIndex
		});
	}

	private void OnPictureChanged(ulong pictureGUID, ulong newPictureGUID, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPicture
		{
			PictureAssetGUID = newPictureGUID,
			PictureGUID = pictureGUID,
			PlayerIndex = playerIndex
		});
	}

	private void OnPicturePreviewChanged(ulong previewPictureGUID, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPicturePreview
		{
			PreviewPictureGUID = previewPictureGUID,
			PlayerIndex = playerIndex
		});
	}

	private void OnAlternateMeshChanged(int index, ulong meshSelected, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeAlternateMesh
		{
			MeshAssetGUID = meshSelected,
			MeshIndex = index,
			PlayerIndex = playerIndex,
			RegisterForUndoRedo = true
		});
		UI.Get<UISelected>(playerIndex).ClearObject();
	}

	private void OnAlternateMeshHovered(int index, ulong meshSelected, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeAlternateMesh
		{
			MeshAssetGUID = meshSelected,
			MeshIndex = index,
			PlayerIndex = playerIndex,
			RegisterForUndoRedo = false
		});
	}

	private void OnAlternateMeshUnhovered(int index, ulong meshSelected, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeAlternateMesh
		{
			MeshAssetGUID = meshSelected,
			MeshIndex = index,
			PlayerIndex = playerIndex,
			RegisterForUndoRedo = false
		});
	}

	private void OnDuplicateClicked(int playerIndex)
	{
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(playerIndex);
		ItemObjectRoot itemSelected = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected;
		uIBuildModeCatalog.SetPipetteInfoForItem(itemSelected.CatalogueGUID);
		SystemManager.Instance.RegisterMessage(new MessageDuplicateItem
		{
			PlayerIndex = playerIndex,
			NeedToConsumeMouseUp = false
		});
	}

	private void OnMoveClicked(int playerIndex)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		ItemObjectRoot itemSelected = hybridPlayer.Player.ItemSelected;
		hybridPlayer.Player.ItemStartingPlacement = itemSelected;
		hybridPlayer.Player.ItemStartingPlacement.MovedItemFromUISelected = true;
	}

	private void OnDeleteClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteItem
		{
			PlayerIndex = playerIndex
		});
	}

	private void OnFlipClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageFlipItem
		{
			PlayerIndex = playerIndex
		});
	}

	private void OnFlipWallClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageRotateItem
		{
			PlayerIndex = playerIndex
		});
	}

	private void OnTextChanged(string newText, ulong textGUID, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemText
		{
			PlayerIndex = playerIndex,
			TextGUID = textGUID,
			NewText = newText
		});
		UI.Get<UISelected>(playerIndex).ClearObject();
	}

	private void OnSwatchChanged(Swatch newSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemSwatch
		{
			PlayerIndex = playerIndex,
			Swatch = newSwatch
		});
	}

	private void OnPreviewSwatchChange(Swatch previewSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPreview
		{
			PlayerIndex = playerIndex,
			PreviewSwatch = previewSwatch
		});
	}

	private void OnSkinChanged(Skin skin, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemSkin
		{
			PlayerIndex = playerIndex,
			Skin = skin
		});
	}

	private void OnConfirmMoveLot(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageConfirmMoveLot
		{
			PlayerIndex = playerIndex
		});
	}

	private void OnCancelMoveLot(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageCancelMoveLot
		{
			PlayerIndex = playerIndex
		});
	}

	private void OnDefaultSwatchChanged(ulong swatchGUID, int playerIndex)
	{
		ulong catalogueGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected.Item.Root.CatalogueGUID;
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(catalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.DefaultSwatch = swatchGUID;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetDefaultSwatch(swatchGUID);
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(swatchGUID);
		ItemThumbnailManager.Instance.CreateRequest(catalogueGUID, null, swatchByGUID.GetColors(), 0, true);
	}

	private void OnSwatchGroupChange(ulong groupGUID, int playerIndex)
	{
		ulong catalogueGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected.Item.Root.CatalogueGUID;
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(catalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.SwatchGroup = groupGUID;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetSwatchGroup(groupGUID);
	}

	private void OnSwatchThumbnailChange(SwatchThumbnailType thumbnailType, int playerIndex)
	{
		ulong catalogueGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected.Item.Root.CatalogueGUID;
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(catalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.SwatchThumbnailType = thumbnailType;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetSwatchThumbnailType(thumbnailType);
	}

	private void OnColorZoneNameChange(ulong newName, int index, int playerIndex)
	{
		ulong catalogueGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected.Item.Root.CatalogueGUID;
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(catalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		UlongAndGuid[] array = item.ColorZoneNames;
		int num = (int)(item.SwatchColorZoneCount + 1);
		if (item.ColorZoneNames == null || item.ColorZoneNames.Length != num)
		{
			array = new UlongAndGuid[num];
			if (item.ColorZoneNames != null)
			{
				for (int i = 0; i < item.ColorZoneNames.Length; i++)
				{
					array[i] = item.ColorZoneNames[i];
				}
			}
		}
		array[index] = newName;
		item.ColorZoneNames = array;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).ColorZoneNames_SetArraySize(num);
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}

	private void OnChangeFastTravelDestination(int playerIndex)
	{
		ItemObjectRoot root = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemSelected.Item.Root;
		if (root.FastTravelDestination == Vector3.zero)
		{
			root.FastTravelDestination = root.CubeTransform.LocalPosition;
		}
		SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
		{
			PlayerIndex = playerIndex,
			ItemToChangeFastTravelDestination = root
		});
		LotManager.Instance.GetLotByGUID(root.LotPlacedOnGUID).IsSaveDirty = true;
	}
}
