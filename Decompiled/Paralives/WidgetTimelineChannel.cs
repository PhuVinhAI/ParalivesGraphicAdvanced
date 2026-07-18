using UnityEngine;

public class WidgetTimelineChannel : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public UIList UIListItems;

	public WidgetTimeline WidgetTimeline { get; private set; }

	public ulong ChannelID { get; private set; }

	public int PushedAtFrame { get; private set; }

	public void Push(WidgetTimeline widgetTimeline, ulong channelID, ulong itemID, float itemStartTime, float itemEndTime, string itemName, Color color, float height)
	{
		WidgetTimeline = widgetTimeline;
		PushedAtFrame = Time.frameCount;
		ChannelID = channelID;
		WidgetTimelineItem widgetTimelineItem = null;
		foreach (WidgetTimelineItem currentItem in UIListItems.CurrentItems)
		{
			if (currentItem.ChannelID == channelID && currentItem.ItemID == itemID)
			{
				widgetTimelineItem = currentItem;
				break;
			}
		}
		if (widgetTimelineItem == null)
		{
			widgetTimelineItem = UIListItems.CreateItem<WidgetTimelineItem>();
		}
		widgetTimelineItem.Push(this, channelID, itemID, itemStartTime, itemEndTime, itemName, color, height);
		float pixelsPerUnit = WidgetTimeline.PixelsPerUnit;
		float x = (WidgetTimeline.TimeFrameEnd - WidgetTimeline.TimeFrameStart) * pixelsPerUnit;
		RectTransform.sizeDelta = new Vector2(x, height);
	}

	public void DeleteChannelsThatWereNotPushedThisFrame()
	{
		for (int i = 0; i < UIListItems.CurrentItems.Count; i++)
		{
			if (((WidgetTimelineItem)UIListItems.CurrentItems[i]).PushedAtFrame < Time.frameCount)
			{
				UIListItems.DeactivateAndPoolItemAtIndex(i);
				i--;
			}
		}
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		UIListItems.DeactivateAndPoolAllItems();
	}
}
