using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPremadeLotSelectionItem : UIListItemBase
{
	public TextMeshProUGUI NameLabel;

	public Image ThumbnailImage;

	public GameObject UserIcon;

	public GameObject WorkshopIcon;

	public GameObject ParalivesIcon;

	private UIPremadeLotSelection _premadeLotSelection;

	private AssetLot _assetItem;

	public void Init(UIPremadeLotSelection premadeLotSelection, AssetLot lot)
	{
		_premadeLotSelection = premadeLotSelection;
		_assetItem = lot;
		string text = ((lot.PremadeLotName == null || lot.PremadeLotName == "") ? lot.GUID.ToString() : lot.PremadeLotName);
		NameLabel.text = text;
		base.IsOn = false;
		if (lot.ThumbnailSprite != null)
		{
			ThumbnailImage.sprite = lot.ThumbnailSprite;
		}
		var (active, active2, active3) = lot.GetCreatedByStatus();
		UserIcon.SetActive(active);
		ParalivesIcon.SetActive(active2);
		WorkshopIcon.SetActive(active3);
	}

	protected override void OnClick()
	{
		base.OnClick();
		base.IsOn = true;
		_premadeLotSelection.OnItemSelected(_assetItem, this);
		ClickedAudio.PlayAudioContainer();
	}
}
