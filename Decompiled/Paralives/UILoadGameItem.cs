using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILoadGameItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public Image ImageThumbnail;

	public TextMeshProUGUI LabelName;

	public TextMeshProUGUI LabelTotalPlaytime;

	public UIContainer Buttons;

	[Header("Autosaves")]
	public UIContainer AutoSaveButton;

	public TranslatedText AutoSaveLabel;

	public GameObject AutoSaveContainer;

	public RectTransform AutoSaveRect;

	public UIList AutoSaveList;

	public Transform AutoSaveButtonArrow;

	private UILoadGame _uiLoadGame;

	private Sprite _thumbnailSprite;

	private long _lastSaveTime;

	private List<AssetSavedGame> _autoSaves = new List<AssetSavedGame>();

	private bool _showAutosaves;

	public AssetSavedGame AssetSavedGame { get; set; }

	public void Init(UILoadGame uiLoadGame, AssetSavedGame savedGame, int indexInUIList, List<AssetSavedGame> autoSaves)
	{
		_uiLoadGame = uiLoadGame;
		bool flag = RectTransform.IsVisibleFrom(uiLoadGame.PlayerOwner.HybridCamera.UICamera);
		if (!flag || uiLoadGame.FrameVisible % 8f != (float)(indexInUIList % 8))
		{
			return;
		}
		Buttons.IsVisible = base.IsMouseHovered;
		AutoSaveButton.IsVisible = base.IsMouseHovered && _autoSaves.Count > 0;
		AutoSaveLabel.TextColor = ((base.IsMouseHovered && _autoSaves.Count > 0) ? Color.white : Color.clear);
		if (savedGame != AssetSavedGame)
		{
			AssetSavedGame = savedGame;
			_autoSaves = autoSaves;
			LabelName.text = savedGame.FileNameNoExtension;
			LabelTotalPlaytime.text = FormatService.GetTime(AssetSavedGame.Playtime);
			AutoSaveLabel.SetParameters(_autoSaves.Count.ToString());
			_showAutosaves = false;
			RefreshAutoSaveContainerVisibility();
		}
		if (flag && savedGame.LastSaveTime != _lastSaveTime)
		{
			_lastSaveTime = savedGame.LastSaveTime;
			if (_thumbnailSprite != null)
			{
				Object.Destroy(_thumbnailSprite);
			}
			if (AssetSavedGame.ThumbnailTexture != null)
			{
				_thumbnailSprite = Sprite.Create(AssetSavedGame.ThumbnailTexture, new Rect(0f, 0f, AssetSavedGame.ThumbnailTexture.width, AssetSavedGame.ThumbnailTexture.height), new Vector2(0.5f, 0.5f), 1f);
				ImageThumbnail.sprite = _thumbnailSprite;
			}
		}
	}

	protected override void OnListItemClicked()
	{
		OnClicked();
	}

	public void OnClicked()
	{
		if (_uiLoadGame.CanClick)
		{
			_uiLoadGame.CanClick = false;
			base.OnListItemClicked();
			UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(_uiLoadGame.PlayerOwnerIndex);
			uITransitionFade.ActionFadedIn = LoadGame;
			uITransitionFade.Show();
		}
	}

	private void LoadGame()
	{
		_uiLoadGame.Hide();
		SavedGameManager.Instance.LoadGame(AssetSavedGame.GUID);
	}

	public void OnDeleteButtonClicked()
	{
		if (_uiLoadGame.CanClick)
		{
			UI.Get<UIPrompt>().ShowYesNo("UIPrompt_Delete", "UIPrompt_DeleteSaveGameWarning", OnDeleteConfirmCallback, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	private void OnDeleteConfirmCallback()
	{
		AssetManager.Instance.DeleteAsset(AssetSavedGame);
		foreach (AssetSavedGame autoSafe in _autoSaves)
		{
			AssetManager.Instance.DeleteAsset(autoSafe);
		}
		if (SavedGameManager.Instance.HasAtLeastOneSavedGame())
		{
			_uiLoadGame.RefreshCachedSavedGameAssetList();
		}
		else
		{
			_uiLoadGame.Hide();
		}
	}

	public void OnEditButtonClicked()
	{
		if (_uiLoadGame.CanClick)
		{
			UI.Get<UIForm>(_uiLoadGame.PlayerOwnerIndex).Show("UILoadGame_EditSaveName", new UIFormItemData
			{
				LabelKey = "UILoadGame_SaveFileName",
				InputFieldText = AssetSavedGame.FileNameNoExtension,
				Multiline = false,
				CharacterLimit = 32,
				SetAction = delegate(int index, string newFileName)
				{
					OnEditSaveFileNameCallback(newFileName);
				}
			});
		}
	}

	private void OnEditSaveFileNameCallback(string newText)
	{
		if (newText == AssetSavedGame.FileNameNoExtension || newText.Trim().Length == 0)
		{
			return;
		}
		AssetManager.Instance.RenameAsset(AssetSavedGame.GUID, newText);
		LabelName.text = AssetSavedGame.FileNameNoExtension;
		foreach (AssetSavedGame autoSafe in _autoSaves)
		{
			string text = autoSafe.FileNameNoExtension.Substring(autoSafe.FileNameNoExtension.IndexOf(" (autosave"));
			AssetManager.Instance.RenameAsset(autoSafe.GUID, newText + text);
		}
	}

	public void OnDuplicateButtonClicked()
	{
		if (!_uiLoadGame.CanClick)
		{
			return;
		}
		int num = 1;
		string text = "";
		do
		{
			string text2 = AssetSavedGame.FileNameNoExtension;
			if (!text2.CustomStartsWith("Copy of "))
			{
				text2 = "Copy of " + text2;
			}
			if (text2.Contains("("))
			{
				text2 = text2.Substring(0, text2.LastIndexOf('(') - 1);
			}
			text = AssetSavedGame.FilePathNoName + text2 + " (" + num + ")." + AssetSavedGame.FileExtension;
			num++;
		}
		while (AssetManager.Instance.GetAssetAtPath(text) != null);
		try
		{
			_ = (AssetSavedGame)AssetManager.Instance.CopyAssetPackage(AssetSavedGame.FilePath, text, ModManager.Instance.MySavedGamesMod.GUID, autoLoad: true, changeChildAssetGUIDs: false, 0uL);
		}
		catch (IOException ex)
		{
			string message = ex.Message;
			if (ex.Message.Contains("112"))
			{
				message = TranslationManager.Get("UILoadGame_NotEnoughSpaceOnDisk");
				UI.Get<UIPrompt>(0).ShowErrorOk(message, null, 0uL);
			}
			return;
		}
		_uiLoadGame.RefreshCachedSavedGameAssetList();
	}

	private void OnDestroy()
	{
		if (_thumbnailSprite != null)
		{
			Object.Destroy(_thumbnailSprite);
		}
	}

	public void ToggleShowAutoSaves()
	{
		_showAutosaves = !_showAutosaves;
		RefreshAutoSaveContainerVisibility();
	}

	private void RefreshAutoSaveContainerVisibility()
	{
		AutoSaveButtonArrow.localEulerAngles = new Vector3(0f, 0f, _showAutosaves ? 90f : (-90f));
		AutoSaveContainer.SetActive(_showAutosaves);
		int num = 0;
		foreach (AssetSavedGame autoSafe in _autoSaves)
		{
			AutoSaveList.GetOrReplaceItemAtIndex<UILoadGameItemAutoSave>(num).Init(_uiLoadGame, autoSafe);
			num++;
		}
		AutoSaveList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LayoutRebuilder.ForceRebuildLayoutImmediate(AutoSaveRect);
		RectTransform.sizeDelta = new Vector2(760f, 214f + (_showAutosaves ? AutoSaveRect.sizeDelta.y : 0f));
		AutoSaveRect.anchoredPosition = new Vector2(-8f, 0f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.parent.GetComponent<RectTransform>());
	}
}
