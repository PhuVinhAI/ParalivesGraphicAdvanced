using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPremadeHouseholdSelectionItem : UIListItemBase
{
	public TextMeshProUGUI HouseholdName;

	public SmallCharacterThumbnailList CharacterList;

	public GameObject ThumbnailContainer;

	public Image Thumbnail;

	public GameObject UserIcon;

	public GameObject WorkshopIcon;

	public GameObject ParalivesIcon;

	private UIPremadeHouseholdSelection _householdSelection;

	private AssetHousehold _assetItem;

	public void Init(AssetHousehold household, UIPremadeHouseholdSelection householdSelection)
	{
		_assetItem = household;
		_householdSelection = householdSelection;
		HouseholdName.text = household.Data.GetHouseholdName();
		RefreshThumbnail(household.ThumbnailSprite);
		var (active, active2, active3) = household.GetCreatedByStatus();
		UserIcon.SetActive(active);
		ParalivesIcon.SetActive(active2);
		WorkshopIcon.SetActive(active3);
	}

	public void RefreshThumbnail(Sprite thumbnail)
	{
		if (thumbnail == null)
		{
			ThumbnailContainer.SetActive(value: false);
			CharacterList.gameObject.SetActive(value: true);
			CharacterList.UpdateCharacters(_assetItem.Data.Characters);
		}
		else
		{
			ThumbnailContainer.SetActive(value: true);
			CharacterList.gameObject.SetActive(value: false);
			Thumbnail.sprite = thumbnail;
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		base.IsOn = true;
		_householdSelection.OnItemSelected(_assetItem, this);
		ClickedAudio.PlayAudioContainer();
	}
}
