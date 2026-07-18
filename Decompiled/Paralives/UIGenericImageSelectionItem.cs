using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGenericImageSelectionItem : UIListItemBase
{
	public Image MainImage;

	public TextMeshProUGUI LabelName;

	public Image OverlayImage;

	public TooltipOpenerSimple TooltipOpener;

	private UIGenericImageSelection _imageSelection;

	private Material _defaultMaterial;

	private bool _materialSet;

	public UIGenericImageSelectionItemData ItemData { get; private set; }

	public void Init(UIGenericImageSelection imageSelection, UIGenericImageSelectionItemData itemData)
	{
		if (!_materialSet)
		{
			_materialSet = true;
			_defaultMaterial = MainImage.material;
		}
		ItemData = itemData;
		_imageSelection = imageSelection;
		MainImage.sprite = itemData.Sprite;
		OverlayImage.gameObject.SetActive(itemData.OverlaySprite != null);
		if (itemData.OverlaySprite != null)
		{
			OverlayImage.sprite = itemData.OverlaySprite;
		}
		LabelName.text = itemData.Name;
		if (itemData.MaterialOverride != null)
		{
			MainImage.material = itemData.MaterialOverride;
		}
		else
		{
			MainImage.material = _defaultMaterial;
		}
		TooltipOpener.TextToShow = ItemData.Tooltip;
	}

	protected override void OnClick()
	{
		base.OnClick();
		base.IsOn = true;
		_imageSelection.OnItemSelected(ItemData);
		ClickedAudio.PlayAudioContainer();
	}

	protected override void OnHoverGained()
	{
		base.OnHoverGained();
		_imageSelection.OnItemHovered(ItemData);
	}

	protected override void OnHoverLost()
	{
		_imageSelection.OnItemUnhovered();
	}
}
