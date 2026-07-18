using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UINotificationItem : UIContainer
{
	[Header("References")]
	public TranslatedText LabelNotificationText;

	public GameObject PanelCharacterPortrait;

	public Image ImageCharacterPortrait;

	private NotificationData _notificationData;

	private float _timer;

	public void Init(NotificationData notificationToStartDisplaying, Notification notification)
	{
		_timer = 0f;
		_notificationData = notificationToStartDisplaying;
		bool flag = notificationToStartDisplaying.CharacterGUIDs != null && notificationToStartDisplaying.CharacterGUIDs.Length >= 1;
		PanelCharacterPortrait.SetActive(flag);
		if (flag)
		{
			ImageCharacterPortrait.sprite = AssetManager.Instance.GetCharacter(notificationToStartDisplaying.CharacterGUIDs[0]).ThumbnailSprite;
		}
		if (notification.OverrideDefaultNotificationAudio)
		{
			notification.AudioToPlay.Play();
		}
		else
		{
			Settings.Get<Notifications>().SideNotificationDefaultAudio.Play();
		}
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		_timer += Time.unscaledDeltaTime;
		if (_timer > Settings.Get<Notifications>().SideNotificationDisplayDuration)
		{
			_notificationData.IsDoneBeingDisplayed = true;
		}
		if (_notificationData.IsVisualDirty)
		{
			_notificationData.IsVisualDirty = false;
			_timer = 0f;
			Notification notificationByGUID = Settings.Get<Notifications>().GetNotificationByGUID(_notificationData.NotificationGUID);
			if (notificationByGUID.CanBeCombined && _notificationData.WasCombined && notificationByGUID.CombinedTitleOverride != 0L)
			{
				LabelNotificationText.Key = TranslationManager.GetKeyOfTranslationItemByGUID(notificationByGUID.CombinedTitleOverride);
			}
			else
			{
				LabelNotificationText.Key = "Notification_" + notificationByGUID.DisplayName;
			}
			if (_notificationData.CharacterGUIDs != null && _notificationData.CharacterGUIDs.Length >= 1)
			{
				LabelNotificationText.SetGenderGUID(PersonalityManager.Instance.GetGenderFromPronouns(CharacterManager.Instance.GetCharacterByGUID(_notificationData.CharacterGUIDs[0])));
			}
			LabelNotificationText.SetParameters(NotificationManager.Instance.GetTranslationParametersOfNotification(_notificationData));
		}
		if (_notificationData.IsDoneBeingDisplayed)
		{
			Hide();
		}
	}

	public void OnCloseButtonClicked()
	{
		DeactiveAndPool();
	}

	private void DeactiveAndPool()
	{
		_notificationData.IsDoneBeingDisplayed = true;
		base.gameObject.SetActive(value: false);
	}
}
