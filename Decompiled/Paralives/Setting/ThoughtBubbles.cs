using UnityEngine;

namespace Setting;

public class ThoughtBubbles : SettingBase
{
	public ThoughtBubble[] AllThoughtBubbles;

	public float Offset = 0.3f;

	[Tooltip("The thought bubbles are not visible when too far away otherwise you see all of them when looking at the town from the mountain. X is the maximum distance from the camera look target at which the bubble is visible when the camera is zoomed in and Y is when the camera is zoomed out. A linear lerp is done between the 2 based on the current camera zoom ratio.")]
	public Vector2 VisibleAtDistanceOfCameraLookTarget;

	public ThoughtBubble GetBubbleByGUID(ulong guid)
	{
		ThoughtBubble[] allThoughtBubbles = AllThoughtBubbles;
		foreach (ThoughtBubble thoughtBubble in allThoughtBubbles)
		{
			if (thoughtBubble.GUID == guid)
			{
				return thoughtBubble;
			}
		}
		return null;
	}
}
