using System.Collections.Generic;
using Setting;

public class NotificationsSetter : SetterBase
{
	public NotificationsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Notifications>();
		Type = typeof(Notifications);
	}

	public void SetEnableCenterOfScreenNotifications(bool enableCenterOfScreenNotifications)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableCenterOfScreenNotifications", typeof(bool), -1, 0uL));
		SetFieldValue(enableCenterOfScreenNotifications);
	}

	public void SetEnableSideNotifications(bool enableSideNotifications)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableSideNotifications", typeof(bool), -1, 0uL));
		SetFieldValue(enableSideNotifications);
	}

	public NotificationSetter AllNotifications_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNotifications", typeof(Notification[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNotifications", typeof(Notification), index, guid));
		return new NotificationSetter
		{
			Setter = this
		};
	}

	public void AllNotifications_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNotifications", typeof(Notification[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllNotifications_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNotifications", typeof(Notification[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetCenterNotificationDuration(float centerNotificationDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CenterNotificationDuration", typeof(float), -1, 0uL));
		SetFieldValue(centerNotificationDuration);
	}

	public void SetCenterNotificationDurationSpacing(float centerNotificationDurationSpacing)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CenterNotificationDurationSpacing", typeof(float), -1, 0uL));
		SetFieldValue(centerNotificationDurationSpacing);
	}

	public void SetCenterNotificationDefaultAudio(ulong centerNotificationDefaultAudio)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CenterNotificationDefaultAudio", typeof(ulong), -1, 0uL));
		SetFieldValue(centerNotificationDefaultAudio);
	}

	public void SetSideNotificationDisplayDuration(float sideNotificationDisplayDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SideNotificationDisplayDuration", typeof(float), -1, 0uL));
		SetFieldValue(sideNotificationDisplayDuration);
	}

	public void SetSideNotificationNewDisplayDelay(float sideNotificationNewDisplayDelay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SideNotificationNewDisplayDelay", typeof(float), -1, 0uL));
		SetFieldValue(sideNotificationNewDisplayDelay);
	}

	public void SetSideNotificationMaxDisplayCount(float sideNotificationMaxDisplayCount)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SideNotificationMaxDisplayCount", typeof(float), -1, 0uL));
		SetFieldValue(sideNotificationMaxDisplayCount);
	}

	public void SetSideNotificationDefaultAudio(ulong sideNotificationDefaultAudio)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SideNotificationDefaultAudio", typeof(ulong), -1, 0uL));
		SetFieldValue(sideNotificationDefaultAudio);
	}

	public NotificationsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
