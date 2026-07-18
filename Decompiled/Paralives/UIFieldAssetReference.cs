using System.IO;
using Setting;
using UnityEngine;

public class UIFieldAssetReference : UIField
{
	private const string _displayTextNoneSelected = "None";

	public AssetType AssetType { get; set; }

	public ulong CurrentGUIDValue { get; private set; } = ulong.MaxValue;

	public bool ShouldShowEditButton { get; set; } = true;

	private PrefabCreationData PrefabCreationData
	{
		get
		{
			return PlayerManager.Instance.GetHybridPlayer(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Player.NewPrefabData;
		}
		set
		{
			PlayerManager.Instance.GetHybridPlayer(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Player.NewPrefabData = value;
		}
	}

	public override void SetValue(object fieldObject)
	{
		ulong num = (ulong)fieldObject;
		if (num != CurrentGUIDValue)
		{
			CurrentGUIDValue = num;
			string empty = string.Empty;
			empty = ((num != 0L) ? AssetManager.Instance.GetAssetName(num) : "None");
			if (empty == string.Empty)
			{
				empty = num.ToString();
			}
			UIFieldGameObject.ButtonActionLabel.text = empty;
		}
		if (UIFieldGameObject.ButtonSearch != null)
		{
			UIFieldGameObject.ButtonSearch.SetActive(ShouldShowEditButton && (AssetType == AssetType.Prefab || CurrentGUIDValue != 0));
		}
	}

	public override void OnActionButtonClicked()
	{
		OpenAssetSelectionUI();
	}

	private void OpenAssetSelectionUI()
	{
		AssetManager.Instance.ShowAssetSelectionUI(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), base.ComponentVisual.UIInspector.PlayerOwnerIndex, CurrentGUIDValue, AssetType, OnAssetSelected);
	}

	public void OnAssetSelected(UIContextMenuItemData[] selectedItems)
	{
		int num = 0;
		if (num < selectedItems.Length)
		{
			UIContextMenuItemData uIContextMenuItemData = selectedItems[num];
			SetFieldValue(uIContextMenuItemData.ItemGUID);
		}
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		if (AssetType == AssetType.Prefab)
		{
			if (SavedGameManager.Instance.HasLoadedSavedGame)
			{
				UI.Get<UIPrompt>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).ShowErrorOk("UIPrompt_EditPrefabWithGameLoadedError", null, 0uL);
				return;
			}
			if (CurrentGUIDValue == 0L)
			{
				PrefabCreationData = new PrefabCreationData();
				UI.Get<UIInspectorPopup>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Show(PrefabCreationData, "UIInspectorPopup_CreateAPrefab", null, null, PrefabNameEntered, UIInspectorPopup.UIInspectorPopupPosition.Center, hideOnOutsideClick: false, doesNotNeedToChangeField: true);
				return;
			}
			if (ModManager.Instance.IsMainModBeingEdited)
			{
				UI.Get<UIModEditor>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Hide();
				AssetPrefab prefabToEdit = AssetManager.Instance.GetAsset(CurrentGUIDValue) as AssetPrefab;
				SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
				{
					PlayerIndex = base.ComponentVisual.UIInspector.PlayerOwnerIndex,
					PrefabToEdit = prefabToEdit
				});
				return;
			}
			UI.Get<UIModEditor>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Hide();
			AssetPrefab assetPrefab = AssetManager.Instance.GetAsset(CurrentGUIDValue) as AssetPrefab;
			if (assetPrefab.ModGUID == ModManager.Instance.ModBeingEdited)
			{
				SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
				{
					PlayerIndex = base.ComponentVisual.UIInspector.PlayerOwnerIndex,
					PrefabToEdit = assetPrefab
				});
				return;
			}
			string text = (ModManager.Instance.IsMainModBeingEdited ? Settings.Get<Items>().DefaultPrefabPath : Settings.Get<Items>().ModPrefabPath);
			string text2 = ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + text + "/" + assetPrefab.FileNameNoExtension + ".prefab";
			Directory.CreateDirectory(ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + text);
			string filePath = assetPrefab.FilePath;
			string destinationPath = text2;
			AssetPrefab assetPrefab2 = (AssetPrefab)AssetManager.Instance.CopyAsset(filePath, destinationPath, 0uL);
			assetPrefab2.ModGUID = ModManager.Instance.ModBeingEdited;
			AssetManager.Instance.WriteMetaFile(assetPrefab2);
			SetFieldValue(assetPrefab2.GUID);
			SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
			{
				PlayerIndex = base.ComponentVisual.UIInspector.PlayerOwnerIndex,
				PrefabToEdit = assetPrefab2
			});
			return;
		}
		AssetData asset = AssetManager.Instance.GetAsset(CurrentGUIDValue);
		if (asset != null)
		{
			string popupTitle = asset.FileNameNoExtension + "\n(" + asset.GetType().ToString().Replace("Asset", "") + ")";
			UIInspectorPopup.UIInspectorPopupPosition position = UIInspectorPopup.UIInspectorPopupPosition.Center;
			bool hideOnOutsideClick = true;
			if (PlayerManager.Instance.Players[base.ComponentVisual.UIInspector.PlayerOwnerIndex].State == GameStates.PrefabEditor)
			{
				position = UIInspectorPopup.UIInspectorPopupPosition.TopRight;
				hideOnOutsideClick = false;
			}
			UI.Get<UIInspectorPopup>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Show(asset, popupTitle, null, SaveMetaFileChanges, SaveMetaFileChanges, position, hideOnOutsideClick);
		}
	}

	private void PrefabNameEntered()
	{
		if (PrefabCreationData.NewPrefabName == "")
		{
			UI.Get<UIPrompt>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).ShowErrorOk("UIPrompt_PleaseEnterPrefabName", null, 0uL);
			return;
		}
		string text = (ModManager.Instance.IsMainModBeingEdited ? Settings.Get<Items>().DefaultPrefabPath : Settings.Get<Items>().ModPrefabPath);
		string text2 = ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + text + "/" + PrefabCreationData.NewPrefabName + ".prefab";
		if (AssetManager.Instance.GetAssetAtPath(text2) != null)
		{
			UI.Get<UIPrompt>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).ShowErrorOk("UIPrompt_PrefabWithNameExistError", null, 0uL);
			return;
		}
		if (PrefabCreationData.PrefabToCopy == 0L)
		{
			AssetPrefab assetPrefab = AssetManager.Instance.CreateAssetPrefabInMod(ModManager.Instance.ModBeingEdited, ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + text, PrefabCreationData.NewPrefabName);
			assetPrefab.ModGUID = ModManager.Instance.ModBeingEdited;
			AssetManager.Instance.WriteMetaFile(assetPrefab);
			SetFieldValue(assetPrefab.GUID);
			SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
			{
				PlayerIndex = base.ComponentVisual.UIInspector.PlayerOwnerIndex,
				PrefabToEdit = assetPrefab
			});
		}
		else
		{
			Directory.CreateDirectory(ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + text);
			string filePath = ((AssetPrefab)AssetManager.Instance.GetAsset(PrefabCreationData.PrefabToCopy)).FilePath;
			string destinationPath = text2;
			AssetPrefab assetPrefab2 = (AssetPrefab)AssetManager.Instance.CopyAsset(filePath, destinationPath, 0uL);
			assetPrefab2.ModGUID = ModManager.Instance.ModBeingEdited;
			AssetManager.Instance.WriteMetaFile(assetPrefab2);
			SetFieldValue(assetPrefab2.GUID);
			SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
			{
				PlayerIndex = base.ComponentVisual.UIInspector.PlayerOwnerIndex,
				PrefabToEdit = assetPrefab2
			});
		}
		UI.Get<UIModEditor>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Hide();
	}

	private void SaveMetaFileChanges()
	{
		AssetData asset = AssetManager.Instance.GetAsset(CurrentGUIDValue);
		AssetManager.Instance.WriteMetaFile(asset);
		asset.IsImportDirty = true;
		AssetManager.Instance.ReimportNeeded = true;
	}
}
