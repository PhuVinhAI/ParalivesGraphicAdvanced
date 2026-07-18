using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Notifications : SettingBase
{
	public bool EnableCenterOfScreenNotifications = true;

	public bool EnableSideNotifications = true;

	public Notification[] AllNotifications;

	[Header("Center of screen notifications")]
	[Tooltip("The amount of time (in seconds) for which the notification will be visible.")]
	public float CenterNotificationDuration;

	[Tooltip("How long we wait (in seconds) between notifications if we need to show multiple notifications in a sequence.")]
	public float CenterNotificationDurationSpacing;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong CenterNotificationDefaultAudio;

	[Header("Side of screen notifications")]
	public float SideNotificationDisplayDuration;

	public float SideNotificationNewDisplayDelay;

	public float SideNotificationMaxDisplayCount;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong SideNotificationDefaultAudio;

	public Notification GetNotificationByGUID(ulong notificationGUID)
	{
		Notification[] allNotifications = AllNotifications;
		foreach (Notification notification in allNotifications)
		{
			if (notification.GUID == notificationGUID)
			{
				return notification;
			}
		}
		return null;
	}

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		if (AllNotifications == null)
		{
			return;
		}
		Notification[] allNotifications = AllNotifications;
		foreach (Notification notification in allNotifications)
		{
			notification.ActionTestNotification = delegate
			{
				NotificationData notificationData = new NotificationData
				{
					NotificationGUID = notification.GUID
				};
				if (PlayerManager.Instance.Players[0].GetSelectedCharacterGUID() != 0)
				{
					notificationData.CharacterGUIDs = new ulong[1] { PlayerManager.Instance.Players[0].GetSelectedCharacterGUID() };
				}
				NotificationManager.Instance.ShowNotification(notificationData);
			};
		}
	}
}
