using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOccupationItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI RedNotificationLabel;

	public GameObject RedNotification;

	public TranslatedText LabelStartsIn;

	public UIOccupations UIOccupations;

	public Image OccupationIcon;

	public ulong Occupation { get; private set; }

	public int IndexInCharacterData { get; private set; }

	public void Refresh(AssetCharacter character, int indexInCharacterData)
	{
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[indexInCharacterData];
		Occupations occupations = Settings.Get<Occupations>();
		IndexInCharacterData = indexInCharacterData;
		RedNotificationLabel.text = assetCharacterOccupationData.PendingUpgradeCount.ToString() ?? "";
		RedNotification.SetActive(assetCharacterOccupationData.PendingUpgradeCount != 0);
		int minutesUntilStart = OccupationsManager.Instance.GetMinutesUntilStart(character, indexInCharacterData);
		if (assetCharacterOccupationData.IsActive)
		{
			LabelStartsIn.Key = ((minutesUntilStart < 0) ? "UIOccupations_AlreadyStarted" : "UIOccupations_StartsIn");
		}
		else
		{
			LabelStartsIn.Key = "UIOccupations_PastOccupation";
		}
		LabelStartsIn.SetParameters(FormatService.GetElapsedTimeFromMinutes(minutesUntilStart));
		Occupation = assetCharacterOccupationData.Occupation;
		Occupation occupationByGUID = occupations.GetOccupationByGUID(Occupation);
		Sprite sprite = AssetManager.Instance.GetSprite(occupations.IconWork);
		Sprite sprite2 = AssetManager.Instance.GetSprite(occupations.IconSchool);
		OccupationIcon.sprite = ((occupationByGUID.Type == SchoolJobTypes.Job) ? sprite : sprite2);
	}

	public void OnClickItem()
	{
		UIOccupations.SetSelectedOccupation(IndexInCharacterData);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(Occupation, "Occupations");
	}
}
