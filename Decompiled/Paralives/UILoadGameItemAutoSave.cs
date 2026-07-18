using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILoadGameItemAutoSave : UIListItemBase
{
	public Image ImageThumbnail;

	public TextMeshProUGUI LabelName;

	public TextMeshProUGUI LabelTotalPlaytime;

	private Sprite _thumbnailSprite;

	private UILoadGame _uiLoadGame;

	public AssetSavedGame AssetSavedGame { get; set; }

	public void Init(UILoadGame uiLoadGame, AssetSavedGame savedGame)
	{
		_uiLoadGame = uiLoadGame;
		if (savedGame != AssetSavedGame)
		{
			AssetSavedGame = savedGame;
			string text = savedGame.FileNameNoExtension.Substring(savedGame.FileNameNoExtension.IndexOf("(autosave") + 9).Split(')')[0];
			LabelName.text = TranslationManager.Get("UILoadGame_AutoSave", text);
			LabelTotalPlaytime.text = FormatService.GetTime(AssetSavedGame.Playtime);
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
}
