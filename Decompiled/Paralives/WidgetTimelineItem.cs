using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WidgetTimelineItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public Image ImageBackground;

	public TextMeshProUGUI LabelName;

	public TooltipOpenerSimple TooltipOpener;

	private WidgetTimelineChannel _widgetTimelineChannel;

	private ulong _lastItemID = ulong.MaxValue;

	public int PushedAtFrame { get; private set; }

	public ulong ChannelID { get; private set; }

	public ulong ItemID { get; private set; }

	public float ItemStartTime { get; private set; }

	public float ItemEndTime { get; private set; }

	public void Push(WidgetTimelineChannel widgetTimelineChannel, ulong channelID, ulong itemID, float itemStartTime, float itemEndTime, string itemName, Color color, float height)
	{
		_widgetTimelineChannel = widgetTimelineChannel;
		PushedAtFrame = Time.frameCount;
		ChannelID = channelID;
		ItemID = itemID;
		ItemStartTime = itemStartTime;
		ItemEndTime = itemEndTime;
		if (itemID != _lastItemID)
		{
			_lastItemID = itemID;
			LabelName.text = itemName;
			TooltipOpener.TextToShow = itemName;
		}
		ImageBackground.color = color;
		float pixelsPerUnit = widgetTimelineChannel.WidgetTimeline.PixelsPerUnit;
		float num = (itemEndTime - itemStartTime) * pixelsPerUnit;
		if (num < 7f)
		{
			num = 7f;
		}
		float x = itemStartTime * pixelsPerUnit;
		RectTransform.sizeDelta = new Vector2(num, height);
		RectTransform.localPosition = new Vector2(x, 0f);
	}
}
