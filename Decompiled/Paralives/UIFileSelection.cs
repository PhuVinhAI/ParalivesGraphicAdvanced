using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIFileSelection : UIWindow
{
	public delegate void OnValidatedPath(string path);

	public enum SelectionType
	{
		File,
		Directory
	}

	[Header("References")]
	public UIFileSelectionShortcutItem ShortcutItemModel;

	public TMP_InputField InputFieldPath;

	public TranslatedText TitleTranslatedText;

	public ScrollRect ScrollRect;

	public ParaButton ButtonValidate;

	public UIList ItemList;

	public UIElementHovered PanelToCheckForFocus;

	private string _currentDirectory = string.Empty;

	private List<UIFileSelectionShortcutItem> _currentShortcutItems = new List<UIFileSelectionShortcutItem>();

	private SelectionType _selectionType;

	private List<string> _extensionShown = new List<string>();

	public event OnValidatedPath ActionValidatedPath;

	private void Awake()
	{
		ShortcutItemModel.gameObject.SetActive(value: false);
		CreateShortcutItem("UIFileSelection_Desktop", Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
		CreateShortcutItem("UIFileSelection_Downloads", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads");
		CreateShortcutItem("UIFileSelection_MyDocuments", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
		CreateShortcutItem("UIFileSelection_MyPictures", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
		if (Directory.Exists(UIPhotoMode.PhotoModeSaveDirectory))
		{
			CreateShortcutItem("UIFileSelection_PhotoModePictures", UIPhotoMode.PhotoModeSaveDirectory);
		}
		CreateShortcutItem("UIFileSelection_Mods", ModManager.Instance.DataPath);
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			ButtonValidate.gameObject.SetActive(HasSelectedFile());
		}
	}

	public void Show(OnValidatedPath onValidatedPath, string title = "UIFileSelection_Header", SelectionType selectionType = SelectionType.File, string startingDirectory = "", List<string> extensions = null)
	{
		base.OnShow();
		if (startingDirectory != "")
		{
			_currentDirectory = startingDirectory;
		}
		if (_currentDirectory == string.Empty)
		{
			_currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		}
		_selectionType = selectionType;
		TitleTranslatedText.Key = title;
		_extensionShown.Clear();
		if (extensions != null)
		{
			_extensionShown.AddRange(extensions);
		}
		RefreshDirectoryItems(_currentDirectory);
		this.ActionValidatedPath = onValidatedPath;
		Show();
	}

	public void PreviousDirectory()
	{
		int num = _currentDirectory.LastIndexOf("\\");
		if (num > -1)
		{
			_currentDirectory = _currentDirectory.Substring(0, num);
		}
		num = _currentDirectory.LastIndexOf("\\");
		if (num == -1)
		{
			_currentDirectory += "\\";
		}
		RefreshDirectoryItems(_currentDirectory);
	}

	public void Cancel()
	{
		Hide();
	}

	private void RefreshDirectoryItems(string currentDirectory)
	{
		ScrollRect.normalizedPosition = new Vector2(0f, 1f);
		InputFieldPath.text = currentDirectory;
		ItemList.DeactivateAndPoolAllItems();
		CreateItem(Directory.GetDirectories(currentDirectory), isFolders: true);
		CreateItem(Directory.GetFiles(currentDirectory), isFolders: false);
	}

	private void CreateItem(string[] paths, bool isFolders)
	{
		bool flag = _extensionShown.Count > 0;
		foreach (string text in paths)
		{
			if (flag && !isFolders)
			{
				FileInfo fileInfo = new FileInfo(text);
				if (!_extensionShown.Contains(fileInfo.Extension))
				{
					continue;
				}
			}
			ItemList.CreateItem<UIFileSelectionItem>().Init(text, isFolders);
		}
	}

	private void CreateShortcutItem(Environment.SpecialFolder folder)
	{
		CreateShortcutItem(folder.ToString(), Environment.GetFolderPath(folder));
	}

	private void CreateShortcutItem(string shortcutName, string path)
	{
		if (Directory.Exists(path))
		{
			UIFileSelectionShortcutItem uIFileSelectionShortcutItem = UnityEngine.Object.Instantiate(ShortcutItemModel, ShortcutItemModel.transform.parent);
			uIFileSelectionShortcutItem.gameObject.SetActive(value: true);
			uIFileSelectionShortcutItem.Init(shortcutName, path);
			_currentShortcutItems.Add(uIFileSelectionShortcutItem);
		}
	}

	public void Validate()
	{
		bool flag = false;
		foreach (UIFileSelectionItem currentItem in ItemList.CurrentItems)
		{
			if (currentItem.IsFolder && currentItem.IsOn)
			{
				_currentDirectory = currentItem.Path;
				RefreshDirectoryItems(_currentDirectory);
				break;
			}
		}
		bool flag2 = false;
		if (_selectionType == SelectionType.File && !flag)
		{
			foreach (UIFileSelectionItem currentItem2 in ItemList.CurrentItems)
			{
				if (!currentItem2.IsFolder && currentItem2.IsOn)
				{
					flag2 = true;
					this.ActionValidatedPath?.Invoke(currentItem2.Path);
				}
			}
		}
		if (flag2)
		{
			Hide();
		}
	}

	public void OnValidateButtonClicked()
	{
		bool flag = false;
		if (_selectionType == SelectionType.Directory)
		{
			foreach (UIFileSelectionItem currentItem in ItemList.CurrentItems)
			{
				if (currentItem.IsFolder && currentItem.IsOn)
				{
					flag = true;
					this.ActionValidatedPath?.Invoke(currentItem.Path);
				}
			}
		}
		if (flag)
		{
			Hide();
		}
		else
		{
			Validate();
		}
	}

	public void OnPathEdited(string path)
	{
		if (!Directory.Exists(path))
		{
			path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		}
		_currentDirectory = path;
		RefreshDirectoryItems(_currentDirectory);
	}

	public void OnShortcutItemClicked(string path)
	{
		_currentDirectory = path;
		RefreshDirectoryItems(_currentDirectory);
	}

	public bool HasSelectedFile()
	{
		foreach (UIListItemBase currentItem in ItemList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				return true;
			}
		}
		return false;
	}

	public override void Back()
	{
		Cancel();
	}
}
