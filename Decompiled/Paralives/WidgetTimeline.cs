using UnityEngine;
using UnityEngine.UI;

public class WidgetTimeline : UIContainer
{
	[Header("References")]
	public UIList UIListChannels;

	public ScrollRect ScrollRect;

	public float PixelsPerUnit { get; set; }

	public float TimeFrameStart { get; set; }

	public float TimeFrameEnd { get; set; }

	public void Push(ulong channelID, ulong itemID, float start, float end, string name, Color color, float height)
	{
		WidgetTimelineChannel widgetTimelineChannel = null;
		foreach (WidgetTimelineChannel currentItem in UIListChannels.CurrentItems)
		{
			if (currentItem.ChannelID == channelID)
			{
				widgetTimelineChannel = currentItem;
				break;
			}
		}
		if (widgetTimelineChannel == null)
		{
			widgetTimelineChannel = UIListChannels.CreateItem<WidgetTimelineChannel>();
		}
		widgetTimelineChannel.Push(this, channelID, itemID, start, end, name, color, height);
	}

	private void Update()
	{
		_ = base.IsVisible;
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		for (int i = 0; i < UIListChannels.CurrentItems.Count; i++)
		{
			WidgetTimelineChannel widgetTimelineChannel = (WidgetTimelineChannel)UIListChannels.CurrentItems[i];
			if (widgetTimelineChannel.PushedAtFrame < Time.frameCount)
			{
				UIListChannels.DeactivateAndPoolItemAtIndex(i);
				i--;
			}
			else
			{
				widgetTimelineChannel.DeleteChannelsThatWereNotPushedThisFrame();
			}
		}
	}
}
