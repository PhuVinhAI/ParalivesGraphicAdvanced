using UnityEngine;
using UnityEngine.UI;

public class UIThoughtBubblesItem : UIListItemBase
{
	public Image ThoughtBubbleImage;

	public RectTransform RectTransform;

	public void SetUIPosition(Vector3 uiPosition)
	{
		base.transform.localPosition = Vector3.zero;
		RectTransform.anchoredPosition = Vector2.zero;
		RectTransform.anchorMin = uiPosition;
		RectTransform.anchorMax = uiPosition;
	}
}
