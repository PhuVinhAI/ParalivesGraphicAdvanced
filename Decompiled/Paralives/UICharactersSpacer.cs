using UnityEngine;
using UnityEngine.UI;

public class UICharactersSpacer : UIListItemBase
{
	public RectTransform Rect;

	public RectTransform ParentRect;

	public void SetWidth(float width)
	{
		if (Rect.sizeDelta.x != width)
		{
			Rect.sizeDelta = new Vector2(width, Rect.sizeDelta.y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(ParentRect);
		}
	}
}
