using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UINotifications : UIWindow
{
	[Header("Center of screen notifications")]
	public UIContainer UIContainerCenterNotification;

	public TranslatedText LabelCenterNotificationTitle;

	public TranslatedText LabelCenterNotificationSubtitle;

	public Color TitleDefaultColor;

	public Color SubtitleDefaultColor;

	[Header("Side of screen notifications")]
	public UINotificationItem NotificationItemModel;

	private NotificationData _currentCenterOfScreenNotification;

	private float _currentCenterOfScreenNotificationTimer;

	private List<UINotificationItem> _sideOfScreenNotificationItems = new List<UINotificationItem>();

	private float _lastTimeStartedToDisplaySideOfScreenNotification;

	private void Update()
	{
		if (base.IsVisible)
		{
			Notifications setting = Settings.Get<Notifications>();
			UpdateCenterOfScreenNotifications(setting);
			UpdateSideOfScreenNotifications(setting);
		}
	}

	private void UpdateCenterOfScreenNotifications(Notifications setting)
	{
		NotificationData notificationData = NotificationManager.Instance.PullNotificationToStartDisplaying(isCenterOfScreenNotification: true);
		if (notificationData != null)
		{
			Notification notificationByGUID = setting.GetNotificationByGUID(notificationData.NotificationGUID);
			if (notificationByGUID != null)
			{
				_currentCenterOfScreenNotification = notificationData;
				_currentCenterOfScreenNotificationTimer = 0f;
				UIContainerCenterNotification.Show();
				if (notificationByGUID.OverrideDefaultNotificationAudio)
				{
					notificationByGUID.AudioToPlay.Play();
				}
				else
				{
					setting.CenterNotificationDefaultAudio.Play();
				}
			}
		}
		if (_currentCenterOfScreenNotification == null)
		{
			return;
		}
		_currentCenterOfScreenNotificationTimer += Time.unscaledDeltaTime;
		if (_currentCenterOfScreenNotificationTimer >= setting.CenterNotificationDuration && UIContainerCenterNotification.IsVisible)
		{
			UIContainerCenterNotification.Hide();
		}
		if (_currentCenterOfScreenNotificationTimer >= setting.CenterNotificationDuration + setting.CenterNotificationDurationSpacing)
		{
			_currentCenterOfScreenNotification.IsDoneBeingDisplayed = true;
		}
		if (!_currentCenterOfScreenNotification.IsVisualDirty)
		{
			return;
		}
		_currentCenterOfScreenNotification.IsVisualDirty = false;
		_currentCenterOfScreenNotificationTimer = 0f;
		Notification notificationByGUID2 = setting.GetNotificationByGUID(_currentCenterOfScreenNotification.NotificationGUID);
		if (notificationByGUID2.CanBeCombined && _currentCenterOfScreenNotification.WasCombined && notificationByGUID2.CombinedTitleOverride != 0L)
		{
			LabelCenterNotificationTitle.Key = TranslationManager.GetKeyOfTranslationItemByGUID(notificationByGUID2.CombinedTitleOverride);
		}
		else
		{
			LabelCenterNotificationTitle.Key = "Notification_" + notificationByGUID2.DisplayName;
		}
		if (notificationByGUID2.Subtitle != 0L)
		{
			if (notificationByGUID2.CanBeCombined && _currentCenterOfScreenNotification.WasCombined && notificationByGUID2.CombinedSubtitleOverride != 0L)
			{
				LabelCenterNotificationSubtitle.Key = TranslationManager.GetKeyOfTranslationItemByGUID(notificationByGUID2.CombinedSubtitleOverride);
			}
			else
			{
				LabelCenterNotificationSubtitle.Key = TranslationManager.GetKeyOfTranslationItemByGUID(notificationByGUID2.Subtitle);
			}
		}
		else
		{
			LabelCenterNotificationSubtitle.Key = "";
			LabelCenterNotificationSubtitle.Text.text = "";
		}
		string[] translationParametersOfNotification = NotificationManager.Instance.GetTranslationParametersOfNotification(_currentCenterOfScreenNotification);
		LabelCenterNotificationTitle.SetParameters(translationParametersOfNotification);
		LabelCenterNotificationSubtitle.SetParameters(translationParametersOfNotification);
		if (_currentCenterOfScreenNotification.CharacterGUIDs != null && _currentCenterOfScreenNotification.CharacterGUIDs.Length >= 1)
		{
			ulong genderFromPronouns = PersonalityManager.Instance.GetGenderFromPronouns(CharacterManager.Instance.GetCharacterByGUID(_currentCenterOfScreenNotification.CharacterGUIDs[0]));
			LabelCenterNotificationTitle.SetGenderGUID(genderFromPronouns);
			LabelCenterNotificationSubtitle.SetGenderGUID(genderFromPronouns);
		}
		LabelCenterNotificationTitle.Text.color = (notificationByGUID2.OverridesColors ? notificationByGUID2.TitleColor : TitleDefaultColor);
		LabelCenterNotificationSubtitle.Text.color = (notificationByGUID2.OverridesColors ? notificationByGUID2.SubitleColor : SubtitleDefaultColor);
	}

	private void UpdateSideOfScreenNotifications(Notifications setting)
	{
		int num = GetVisibleSideOfScreenNotificationsCount();
		if ((float)num < setting.SideNotificationMaxDisplayCount && Time.unscaledTime - _lastTimeStartedToDisplaySideOfScreenNotification > setting.SideNotificationNewDisplayDelay)
		{
			NotificationData notificationData = NotificationManager.Instance.PullNotificationToStartDisplaying(isCenterOfScreenNotification: false);
			if (notificationData != null)
			{
				Notification notificationByGUID = setting.GetNotificationByGUID(notificationData.NotificationGUID);
				if (notificationByGUID != null)
				{
					_lastTimeStartedToDisplaySideOfScreenNotification = Time.unscaledTime;
					UINotificationItem notificationItemInstance = GetNotificationItemInstance();
					notificationItemInstance.gameObject.SetActive(value: true);
					notificationItemInstance.Init(notificationData, notificationByGUID);
					notificationItemInstance.Show();
					num++;
				}
			}
		}
		if (num != 0)
		{
			return;
		}
		foreach (UINotificationItem sideOfScreenNotificationItem in _sideOfScreenNotificationItems)
		{
			if (sideOfScreenNotificationItem.gameObject.activeInHierarchy && !sideOfScreenNotificationItem.IsVisible)
			{
				sideOfScreenNotificationItem.gameObject.SetActive(value: false);
			}
		}
	}

	private UINotificationItem GetNotificationItemInstance()
	{
		foreach (UINotificationItem sideOfScreenNotificationItem in _sideOfScreenNotificationItems)
		{
			if (!sideOfScreenNotificationItem.IsVisible && !sideOfScreenNotificationItem.IsAnimating)
			{
				return sideOfScreenNotificationItem;
			}
		}
		foreach (UINotificationItem sideOfScreenNotificationItem2 in _sideOfScreenNotificationItems)
		{
			if (!sideOfScreenNotificationItem2.gameObject.activeInHierarchy)
			{
				sideOfScreenNotificationItem2.transform.SetAsLastSibling();
				return sideOfScreenNotificationItem2;
			}
		}
		UINotificationItem uINotificationItem = Object.Instantiate(NotificationItemModel, NotificationItemModel.transform.parent);
		_sideOfScreenNotificationItems.Add(uINotificationItem);
		return uINotificationItem;
	}

	private int GetVisibleSideOfScreenNotificationsCount()
	{
		int num = 0;
		foreach (UINotificationItem sideOfScreenNotificationItem in _sideOfScreenNotificationItems)
		{
			if (sideOfScreenNotificationItem.gameObject.activeInHierarchy && sideOfScreenNotificationItem.IsVisible)
			{
				num++;
			}
		}
		return num;
	}
}
