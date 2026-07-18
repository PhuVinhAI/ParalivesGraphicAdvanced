using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;

public class UIPrefabEditor : UIWindow
{
	[Header("References")]
	public UIPrefabEditorHierarchy Hierarchy;

	public UIInspector Inspector;

	public GameObject ButtonAddComponent;

	public GameObject ButtonChangeSkin;

	public Type[] ValidTypes;

	public TextMeshProUGUI SaveLabel;

	private bool _cameraIsDirty = true;

	private bool _needsToSave;

	public AssetPrefab CurrentPrefab { get; set; }

	public GameObject CurrentEditedObject { get; set; }

	private void Start()
	{
		if (Inspector.ActionUserChangedAField == null)
		{
			UIInspector inspector = Inspector;
			inspector.ActionUserChangedAField = (Action)Delegate.Combine(inspector.ActionUserChangedAField, (Action)delegate
			{
				SetSaveFlag();
			});
		}
	}

	public void ShowAssetPrefab(AssetPrefab asset)
	{
		if (ValidTypes == null)
		{
			List<Type> list = (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where typeof(ItemObjectComponent).IsAssignableFrom(p)
				select p).ToList();
			list.Sort(delegate(Type a, Type b)
			{
				if (a == typeof(ItemCubeTransform))
				{
					return -1;
				}
				if (b == typeof(ItemCubeTransform))
				{
					return 1;
				}
				if (a == typeof(ItemObjectRoot))
				{
					return -1;
				}
				return (b == typeof(ItemObjectRoot)) ? 1 : a.ToString().CompareTo(b.ToString());
			});
			ValidTypes = list.ToArray();
		}
		PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).Player.State = GameStates.PrefabEditor;
		Show();
		_needsToSave = false;
		SaveLabel.text = "Save";
		CurrentPrefab = asset;
		ulong catalogueGUID = 0uL;
		CatalogueItem[] allItems = Settings.Get<Items>().AllItems;
		foreach (CatalogueItem catalogueItem in allItems)
		{
			if (catalogueItem.Prefab == asset.GUID)
			{
				catalogueGUID = catalogueItem.GUID;
				break;
			}
		}
		CurrentEditedObject = CurrentPrefab.Load(forEdition: true, isNestedPrefab: false, catalogueGUID);
		Hierarchy.RecalculateNextFrame();
		CheckForSkinsForButtons();
		_cameraIsDirty = true;
	}

	private void Update()
	{
		if (_cameraIsDirty)
		{
			_cameraIsDirty = false;
			HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).HybridCamera.FreeCamera;
			freeCamera.LookTarget.localEulerAngles = new Vector3(0f, -75f, 0f);
			freeCamera.Distance = 3.7f;
			freeCamera.TargetDistance = 3.7f;
			freeCamera.TargetDistanceSpeed = 0f;
			freeCamera.LookTarget.position = new Vector3(6f, 1.6f, 4f);
			freeCamera.XAngleRatio = 0.65f;
		}
	}

	public void CloseAssetPrefab()
	{
		if (_needsToSave)
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Exit", "UIPrompt_SaveBeforeClosingQuestion", SaveAndClose, defaultIsYes: true, Close, 0uL, 0uL);
		}
		else
		{
			Close();
		}
	}

	public void SetSaveFlag()
	{
		_needsToSave = true;
		SaveLabel.text = "Save*";
	}

	public void RemoveSaveFlag()
	{
		_needsToSave = false;
		SaveLabel.text = "Save";
	}

	private void SaveAndClose()
	{
		SystemManager.Instance.RegisterMessage(new MessageSavePrefabEditorObject
		{
			CloseAfterwards = true,
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public void Close()
	{
		CurrentPrefab = null;
		PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).Player.State = GameStates.LiveMode;
		UIManager.FromPrefabEditor = true;
		SystemManager.Instance.RegisterMessage(new MessageUnloadPrefabEditorObject());
		SystemManager.Instance.RegisterMessage(new MessageUnloadGame());
		UIInspectorPopup orNull = UI.GetOrNull<UIInspectorPopup>(base.PlayerOwnerIndex);
		if (orNull != null)
		{
			orNull.Hide();
		}
		UI.Get<UIModEditor>(base.PlayerOwnerIndex).Show();
		Hide();
	}

	public override void Back()
	{
		CloseAssetPrefab();
	}

	private void CheckForSkinsForButtons()
	{
		ItemObjectRoot itemInEditionRoot = ItemManager.Instance.ItemInEditionRoot;
		UIContextMenuItemData[] validSkinsAsContextMenuItems = itemInEditionRoot.GetValidSkinsAsContextMenuItems(itemInEditionRoot.SetupSkin);
		ButtonChangeSkin.SetActive(validSkinsAsContextMenuItems.Length != 0);
	}
}
