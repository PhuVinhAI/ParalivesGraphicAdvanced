using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIStoryboardChannel : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public UIList UIListStoryboardElements;

	[Header("Channel Header")]
	public RectTransform PanelChannelHeadeer;

	public Image ImageChannelIcon;

	public SmallCharacterThumbnailList SmallCharacterThumbnailList;

	public float BaseChannelHeight { get; set; } = 42f;

	public float OffsetAmountWhenElementsOverlap { get; set; } = 14f;

	public void Refresh(UIStoryboards uiStoryboards, float storyboardDuration, List<ulong> charactersInChannel, StoryboardElementType type)
	{
		RectTransform.sizeDelta = new Vector2(storyboardDuration * uiStoryboards.PixelsPerUnit, RectTransform.sizeDelta.y);
		PanelChannelHeadeer.transform.position = new Vector3(uiStoryboards.RectTransformChannelHeaderXPosition.position.x, PanelChannelHeadeer.transform.position.y, PanelChannelHeadeer.transform.position.z);
		bool flag = type == StoryboardElementType.CharacterAnimation || type == StoryboardElementType.CharacterInteraction || type == StoryboardElementType.CharacterPositionAndRotation;
		SmallCharacterThumbnailList.gameObject.SetActive(flag);
		if (flag)
		{
			SmallCharacterThumbnailList.UpdateCharacters(charactersInChannel);
		}
		ImageChannelIcon.sprite = uiStoryboards.GetElementIcon(type);
	}

	public void RefreshElementSorting()
	{
		foreach (UIStoryboardElement currentItem in UIListStoryboardElements.CurrentItems)
		{
			currentItem.HasBeenSorted = false;
		}
		int num = 0;
		UIStoryboardElement uIStoryboardElement = null;
		for (int i = 0; i < UIListStoryboardElements.CurrentItems.Count; i++)
		{
			UIStoryboardElement uIStoryboardElement2 = null;
			foreach (UIStoryboardElement currentItem2 in UIListStoryboardElements.CurrentItems)
			{
				if (!currentItem2.HasBeenSorted && (uIStoryboardElement2 == null || currentItem2.StoryboardElement.Time <= uIStoryboardElement2.StoryboardElement.Time))
				{
					uIStoryboardElement2 = currentItem2;
				}
			}
			uIStoryboardElement2.RectTransform.SetAsLastSibling();
			uIStoryboardElement2.HasBeenSorted = true;
			uIStoryboardElement2.OverlapOffet = ((!(uIStoryboardElement == null)) ? ((uIStoryboardElement2.StoryboardElement.Time >= uIStoryboardElement.StoryboardElement.Time && uIStoryboardElement2.StoryboardElement.Time < uIStoryboardElement.StoryboardElement.Time + (StoryboardManager.Instance.IsStoryboardElementTypeAnEvent(uIStoryboardElement.StoryboardElement.Type) ? 0.01f : uIStoryboardElement.StoryboardElement.Duration) - 0.0002f) ? (uIStoryboardElement.OverlapOffet + 1) : 0) : 0);
			uIStoryboardElement = uIStoryboardElement2;
			num = Mathf.Max(num, uIStoryboardElement2.OverlapOffet);
		}
		RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, BaseChannelHeight + (float)num * OffsetAmountWhenElementsOverlap);
	}
}
