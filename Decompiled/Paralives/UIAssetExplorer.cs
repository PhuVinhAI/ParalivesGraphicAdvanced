using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIAssetExplorer : UIWindow
{
	[Header("References")]
	public UIList UIListFolderItems;

	public UIList UIListHeaderItems;

	public UIList UIListItems;

	public RectTransform ButtonAddRect;

	[Header("Panel Selected Item Properties")]
	public GameObject PanelSelectedItemProperties;

	public TextMeshProUGUI LabelSelectedItemType;

	public GameObject ButtonEditAsset;

	public Image ImageSelectedItemPreview;

	public UIInspector UIInspectorMetaData;

	private string _rootPath;

	private bool _isFolderDataDirty;

	private bool _isFolderListDirty;

	private bool _isFileListDirty;

	private bool _isSelectionDetailsDirty;

	private List<(string, int, bool)> _folderData = new List<(string, int, bool)>();

	private Dictionary<string, bool> _foldedFolders = new Dictionary<string, bool>();

	private Dictionary<string, bool> _selectedFolders = new Dictionary<string, bool>();

	private Dictionary<string, bool> _selectedFiles = new Dictionary<string, bool>();

	private string _lastFileParentFolderToDeselect;

	private AssetData _inspectedMetaDataAsset;

	protected override void OnShow()
	{
		_rootPath = AssetManager.Instance.GetAsset(ModManager.MainModGUID).FilePath;
		_foldedFolders.Clear();
		_isFolderDataDirty = true;
		_isFolderListDirty = true;
		_isFileListDirty = true;
		_isSelectionDetailsDirty = true;
		base.Show();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			UpdateFolderData(_rootPath);
			UpdateFolderList();
			UpdateFileList();
			UpdateSelectionDetails();
			UpdateInputDeleteSelectedAssets();
		}
	}

	private void UpdateFileList()
	{
		if (!_isFileListDirty)
		{
			return;
		}
		_isFileListDirty = false;
		UIListItems.DeactivateAndPoolAllItems();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		int num = 0;
		foreach (var folderDatum in _folderData)
		{
			string item = folderDatum.Item1;
			if (_selectedFolders.ContainsKey(item) && _selectedFolders[item])
			{
				num++;
				list.AddRange(Directory.GetFiles(item));
				list2.AddRange(GetDirectories(item));
			}
		}
		foreach (string item2 in list2)
		{
			if (!item2.CustomEndsWith(".git"))
			{
				string text = item2.Replace('\\', '/');
				GenericFoldableUIItem genericFoldableUIItem = UIListItems.CreateItem<GenericFoldableUIItem>();
				genericFoldableUIItem.Init(Path.GetFileNameWithoutExtension(text), AssetManager.Instance.SpriteIconFolder, OnItemClicked, OnItemSelected);
				genericFoldableUIItem.IsUnfoldable = false;
				genericFoldableUIItem.IsFolder = true;
				genericFoldableUIItem.Path = text;
				genericFoldableUIItem.SetIsOnNoCallback(_selectedFiles.ContainsKey(text) && _selectedFiles[text]);
			}
		}
		foreach (string item3 in list)
		{
			if (!item3.CustomEndsWith(".meta") && !item3.CustomEndsWith(".import") && !item3.CustomEndsWith(".thumbnail"))
			{
				string text2 = item3.Replace('\\', '/');
				GenericFoldableUIItem genericFoldableUIItem2 = UIListItems.CreateItem<GenericFoldableUIItem>();
				genericFoldableUIItem2.Init(Path.GetFileNameWithoutExtension(text2), AssetManager.Instance.GetIconAssociatedWithAssetFileType(item3), OnItemClicked, OnItemSelected);
				genericFoldableUIItem2.IsUnfoldable = false;
				genericFoldableUIItem2.IsFolder = false;
				genericFoldableUIItem2.Path = text2;
				genericFoldableUIItem2.SetIsOnNoCallback(_selectedFiles.ContainsKey(text2) && _selectedFiles[text2]);
			}
		}
	}

	private void OnItemClicked(GenericFoldableUIItem item)
	{
		if (item.IsFolder)
		{
			string key = Directory.GetParent(item.Path).FullName.Replace('\\', '/');
			_foldedFolders[key] = false;
			_selectedFolders.Clear();
			_selectedFolders[item.Path] = true;
			_isFolderListDirty = true;
			_isFileListDirty = true;
		}
	}

	private void OnItemSelected(GenericFoldableUIItem item, bool isSelected)
	{
		if (isSelected)
		{
			List<string> list = new List<string>();
			string text = Directory.GetParent(item.Path).FullName.Replace('\\', '/');
			if (text != _lastFileParentFolderToDeselect)
			{
				foreach (KeyValuePair<string, bool> selectedFile in _selectedFiles)
				{
					if (Directory.GetParent(selectedFile.Key).FullName.Replace('\\', '/') != text)
					{
						list.Add(selectedFile.Key);
					}
				}
				foreach (string item2 in list)
				{
					_selectedFiles[item2] = false;
				}
				_lastFileParentFolderToDeselect = text;
			}
		}
		_selectedFiles[item.Path] = isSelected;
		_isSelectionDetailsDirty = true;
	}

	private void UpdateFolderData(string parentPath, int hierarchyDepth = 0)
	{
		if (_isFolderDataDirty)
		{
			_isFolderDataDirty = false;
			_folderData.Clear();
			UpdateFolderDataRecursive(parentPath, hierarchyDepth);
		}
	}

	private void UpdateFolderDataRecursive(string parentPath, int hierarchyDepth)
	{
		string[] array = GetDirectories(parentPath).ToArray();
		foreach (string text in array)
		{
			if (text.CustomEndsWith(".git"))
			{
				continue;
			}
			string text2 = text.Replace('\\', '/');
			for (int num = _folderData.Count - 1; num >= 0; num--)
			{
				(string, int, bool) tuple = _folderData[num];
				if (tuple.Item1 == parentPath)
				{
					_folderData[num] = (tuple.Item1, tuple.Item2, true);
					break;
				}
			}
			(string, int, bool) item = (text2, hierarchyDepth, false);
			_folderData.Add(item);
			UpdateFolderDataRecursive(text2, hierarchyDepth + 1);
		}
	}

	private void UpdateFolderList()
	{
		if (!_isFolderListDirty)
		{
			return;
		}
		_isFolderListDirty = false;
		UIListFolderItems.DeactivateAndPoolAllItems();
		int num = -1;
		bool flag = false;
		foreach (var (text, num2, isUnfoldable) in _folderData)
		{
			if (!text.CustomEndsWith(".git") && (!flag || num2 <= num))
			{
				bool flag2 = !_foldedFolders.ContainsKey(text) || _foldedFolders[text];
				GenericFoldableUIItem genericFoldableUIItem = UIListFolderItems.CreateItem<GenericFoldableUIItem>();
				genericFoldableUIItem.Init(Path.GetFileName(text), AssetManager.Instance.SpriteIconFolder, OnFolderItemClicked, OnFolderItemSelected, OnFolderItemFolded);
				genericFoldableUIItem.IsFolder = true;
				genericFoldableUIItem.Path = text;
				genericFoldableUIItem.SetOffset(num2);
				genericFoldableUIItem.IsUnfoldable = isUnfoldable;
				genericFoldableUIItem.IsFolded = flag2;
				genericFoldableUIItem.SetIsOnNoCallback(_selectedFolders.ContainsKey(text) && _selectedFolders[text]);
				flag = flag2;
				num = num2;
			}
		}
	}

	private void OnFolderItemClicked(GenericFoldableUIItem item)
	{
	}

	private void OnFolderItemSelected(GenericFoldableUIItem item, bool isSelected)
	{
		_selectedFolders[item.Path] = isSelected;
		_isFileListDirty = true;
	}

	private void OnFolderItemFolded(GenericFoldableUIItem item, bool isFolded)
	{
		_foldedFolders[item.Path] = isFolded;
		_isFolderListDirty = true;
	}

	private void UpdateInputDeleteSelectedAssets()
	{
		if (Input.GetKeyDown(KeyCode.Delete))
		{
			DeleteSelectedAssets();
		}
	}

	private void DeleteSelectedAssets()
	{
		int num = 0;
		foreach (KeyValuePair<string, bool> selectedFile in _selectedFiles)
		{
			if (selectedFile.Value)
			{
				AssetManager.Instance.DeleteAssetAtPath(selectedFile.Key);
				num++;
			}
		}
		if (num > 0)
		{
			_isFileListDirty = true;
		}
	}

	private void UpdateSelectionDetails()
	{
		if (_inspectedMetaDataAsset != null)
		{
			UIInspectorMetaData.CreateOrUpdateComponentVisualFromObject(_inspectedMetaDataAsset);
		}
		if (!_isSelectionDetailsDirty)
		{
			return;
		}
		_isSelectionDetailsDirty = false;
		_inspectedMetaDataAsset = null;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, bool> selectedFile in _selectedFiles)
		{
			if (selectedFile.Value)
			{
				string key = selectedFile.Key;
				AssetData assetAtPath = AssetManager.Instance.GetAssetAtPath(key);
				if (assetAtPath != null)
				{
					string key2 = assetAtPath.AssetType.ToString();
					dictionary[key2] = (dictionary.ContainsKey(key2) ? dictionary[key2] : 0) + 1;
					_inspectedMetaDataAsset = assetAtPath;
				}
			}
		}
		string text = "";
		for (int i = 0; i < dictionary.Count; i++)
		{
			KeyValuePair<string, int> keyValuePair = dictionary.ElementAt(i);
			if (i != 0)
			{
				text += ", ";
			}
			text = text + keyValuePair.Key + ((keyValuePair.Value > 1) ? (" (" + keyValuePair.Value + ")") : "");
		}
		LabelSelectedItemType.text = text;
		ButtonEditAsset.SetActive(_inspectedMetaDataAsset is AssetPrefab || _inspectedMetaDataAsset is AssetText);
		UIInspectorMetaData.gameObject.SetActive(_inspectedMetaDataAsset != null);
		if (_inspectedMetaDataAsset != null)
		{
			UIInspectorMetaData.ClearAllComponentVisual();
			UIInspectorMetaData.ActionUserChangedAField = OnMetaDataChangedByUser;
		}
	}

	private void OnMetaDataChangedByUser()
	{
		AssetManager.Instance.WriteMetaFile(_inspectedMetaDataAsset);
		_inspectedMetaDataAsset.IsImportDirty = true;
		AssetManager.Instance.ReimportNeeded = true;
	}

	public static List<string> GetDirectories(string path, string searchPattern = "*", SearchOption searchOption = SearchOption.AllDirectories)
	{
		if (searchOption == SearchOption.TopDirectoryOnly)
		{
			return Directory.GetDirectories(path, searchPattern).ToList();
		}
		return GetDirectories(path, searchPattern);
	}

	private static List<string> GetDirectories(string path, string searchPattern)
	{
		try
		{
			return Directory.GetDirectories(path, searchPattern).ToList();
		}
		catch (Exception)
		{
			return new List<string>();
		}
	}

	public void OnEditAssetButtonClicked()
	{
		foreach (KeyValuePair<string, bool> selectedFile in _selectedFiles)
		{
			if (!selectedFile.Value)
			{
				continue;
			}
			string key = selectedFile.Key;
			AssetData assetAtPath = AssetManager.Instance.GetAssetAtPath(key);
			if (assetAtPath != null)
			{
				if (assetAtPath is AssetPrefab)
				{
					UI.Get<UIModEditor>(base.PlayerOwnerIndex).Hide();
					SystemManager.Instance.RegisterMessage(new MessageOpenPrefabEditor
					{
						PlayerIndex = base.PlayerOwnerIndex,
						PrefabToEdit = (AssetPrefab)assetAtPath
					});
					Hide();
					break;
				}
				if (assetAtPath is AssetText)
				{
					Hide();
					break;
				}
			}
		}
	}

	public void OnCreateItemButtonClicked()
	{
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonAddRect, new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIAssetExplorer_CreateFolder"),
			ClickAction = OnCreateItemFolder
		}, new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIAssetExplorer_CreatePrefab"),
			ClickAction = OnCreateItemPrefab
		});
	}

	private void OnCreateItemFolder()
	{
		UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UIAssetExplorer_CreateNewFolderTitle", new UIFormItemData
		{
			LabelKey = "UIAssetExplorer_CreateNewFolderLabel",
			SetAction = OnCreateItemFolderName
		});
	}

	private void OnCreateItemFolderName(int field, string name)
	{
		string selectedDirectoryForNewFileCreation = GetSelectedDirectoryForNewFileCreation();
		if (!(selectedDirectoryForNewFileCreation == string.Empty) && !(name == string.Empty))
		{
			Directory.CreateDirectory(GetNewFilePath(selectedDirectoryForNewFileCreation, name, ""));
			_isFolderDataDirty = true;
			_isFolderListDirty = true;
			_isFileListDirty = true;
		}
	}

	private void OnCreateItemPrefab()
	{
		UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UIAssetExplorer_CreateNewPrefabTitle", new UIFormItemData
		{
			LabelKey = "UIAssetExplorer_CreateNewPrefabLabel",
			SetAction = OnCreateItemPrefabName
		});
	}

	private void OnCreateItemPrefabName(int field, string name)
	{
		string selectedDirectoryForNewFileCreation = GetSelectedDirectoryForNewFileCreation();
		if (!(selectedDirectoryForNewFileCreation == string.Empty) && !(name == string.Empty))
		{
			string newFilePath = GetNewFilePath(selectedDirectoryForNewFileCreation, name, "prefab");
			AssetPrefab assetPrefab = new AssetPrefab();
			assetPrefab.FilePath = newFilePath;
			assetPrefab.CreateNewDefault();
			AssetManager.Instance.RegisterAsset(newFilePath, 0uL, autoLoad: true, 0uL);
			_isFileListDirty = true;
		}
	}

	private string GetSelectedDirectoryForNewFileCreation()
	{
		foreach (var folderDatum in _folderData)
		{
			if (_selectedFolders.ContainsKey(folderDatum.Item1) && _selectedFolders[folderDatum.Item1])
			{
				return folderDatum.Item1;
			}
		}
		return string.Empty;
	}

	private string GetNewFilePath(string directory, string name, string extension)
	{
		int num = -1;
		if (extension == "")
		{
			string[] directories = Directory.GetDirectories(directory);
			for (int i = 0; i < directories.Length; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(directories[i]);
				if (fileNameWithoutExtension.CustomStartsWith(name))
				{
					string s = fileNameWithoutExtension.Substring(name.Length).Trim();
					int result = -1;
					if (int.TryParse(s, out result) && result > num)
					{
						num = result;
					}
					else if (num == -1)
					{
						num = 0;
					}
				}
			}
		}
		if (extension != "")
		{
			string[] directories = Directory.GetFiles(directory);
			foreach (string path in directories)
			{
				string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(path);
				if (fileNameWithoutExtension2.CustomStartsWith(name) && Path.GetExtension(path) == "." + extension)
				{
					string s2 = fileNameWithoutExtension2.Substring(name.Length).Trim();
					int result2 = -1;
					if (int.TryParse(s2, out result2) && result2 > num)
					{
						num = result2;
					}
					else if (num == -1)
					{
						num = 0;
					}
				}
			}
		}
		if (num >= 0)
		{
			name = name + " " + (num + 1);
		}
		return directory + "/" + name + "." + extension;
	}
}
