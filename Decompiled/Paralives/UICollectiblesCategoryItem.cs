using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICollectiblesCategoryItem : UIListItemBase
{
	public TooltipOpenerSimple Tooltip;

	public Image BackgroundImage;

	public Image CategoryIcon;

	public Color ColorSelected;

	public Color ColorNotSelected;

	private UICollectibles _uiCollectibles;

	private int _index;

	private void Update()
	{
		BackgroundImage.enabled = _uiCollectibles.SelectedCategoryIndex == _index;
	}

	public void InitCategory(UICollectibles uiCollectibles, CollectibleCategory category, int index)
	{
		CategoryIcon.sprite = AssetManager.Instance.GetSprite(category.Icon);
		Tooltip.TextToShow = category.DisplayName;
		_uiCollectibles = uiCollectibles;
		_index = index;
	}

	public void SetSelected()
	{
		_uiCollectibles.SelectedCategoryIndex = _index;
	}
}
