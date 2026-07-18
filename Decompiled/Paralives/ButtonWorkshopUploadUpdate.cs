using UnityEngine;
using UnityEngine.UI;

public class ButtonWorkshopUploadUpdate : ParaButton
{
	[Header("References")]
	public TooltipOpenerSimple Tooltip;

	public Image Icon;

	public Image Background;

	[Header("Upload vs Up To Date")]
	public Sprite UploadUpdateIcon;

	public Sprite UpToDateIcon;

	public Color UploadUpdateColor;

	public Color UpToDateColor;

	[Header("Logic References")]
	public UIModsItem ModItem;

	public UIPremadeHouseholdSelection PremadeHouseholdSelection;

	public UIPremadeLotSelection PremadeLotSelection;

	private bool _isUpload;

	private bool _isUpdate;

	public void SetStatus(bool isUpload, bool isUpdate, bool isUpToDate)
	{
		_isUpload = isUpload;
		_isUpdate = isUpdate;
		if (isUpload)
		{
			Tooltip.TranslationKeyOfTextToShow = "UIMods_UploadWorkshopItem";
			Icon.sprite = UploadUpdateIcon;
			Background.color = UploadUpdateColor;
			base.Interactable = true;
		}
		else if (isUpdate)
		{
			Tooltip.TranslationKeyOfTextToShow = "UIMods_UpdateWorkshopItem";
			Icon.sprite = UploadUpdateIcon;
			Background.color = UploadUpdateColor;
			base.Interactable = true;
		}
		else if (isUpToDate)
		{
			Tooltip.TranslationKeyOfTextToShow = "UIMods_UpToDate";
			Icon.sprite = UpToDateIcon;
			Background.color = UpToDateColor;
			base.Interactable = false;
		}
	}

	public void OnUploadOrUpdate()
	{
		if (_isUpdate)
		{
			if (ModItem != null)
			{
				ModItem.OnUpdateButtonClick();
			}
			if (PremadeHouseholdSelection != null)
			{
				PremadeHouseholdSelection.OnUpdateButtonClick();
			}
			if (PremadeLotSelection != null)
			{
				PremadeLotSelection.OnUpdateButtonClick();
			}
		}
		if (_isUpload)
		{
			if (ModItem != null)
			{
				ModItem.OnUploadButtonClick();
			}
			if (PremadeHouseholdSelection != null)
			{
				PremadeHouseholdSelection.OnUploadButtonClick();
			}
			if (PremadeLotSelection != null)
			{
				PremadeLotSelection.OnUploadButtonClick();
			}
		}
	}
}
