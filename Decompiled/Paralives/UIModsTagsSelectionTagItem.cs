using UnityEngine;
using UnityEngine.UI;

public class UIModsTagsSelectionTagItem : UIListItemBase
{
	public Image BackgroundLabelImage;

	public Sprite SelectedBackgroundSprite;

	public Sprite UnselectedBackgroundSprite;

	public Color SelectableBackgroundColor;

	public Color UnselectableBackgroundColor;

	public TranslatedText Label;

	private bool _isEditable;

	private bool _isSelected;

	private UIModsTagsSelection _ui;

	private SteamworksService.SteamWorkshopTag _tag;

	public void Init(UIModsTagsSelection ui, SteamworksService.SteamWorkshopTag tag, bool isEditable)
	{
		_tag = tag;
		_isEditable = isEditable;
		_ui = ui;
		Label.Key = tag.TranslationKey;
		Refresh();
	}

	public void Refresh()
	{
		bool isSelected = false;
		foreach (SteamworksService.SteamWorkshopTag selectedTag in _ui.SelectedTags)
		{
			if (selectedTag == _tag)
			{
				isSelected = true;
			}
		}
		_isSelected = isSelected;
		BackgroundLabelImage.sprite = (_isSelected ? SelectedBackgroundSprite : UnselectedBackgroundSprite);
		BackgroundLabelImage.color = (_isEditable ? SelectableBackgroundColor : UnselectableBackgroundColor);
	}

	public void OnToggleTag()
	{
		if (_isEditable)
		{
			if (_isSelected)
			{
				_ui.SelectedTags.Remove(_tag);
				_isSelected = false;
			}
			else
			{
				_ui.SelectedTags.Add(_tag);
				_isSelected = true;
			}
			Refresh();
		}
	}
}
