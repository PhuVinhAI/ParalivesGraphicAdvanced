using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStoryboardsImageAndTextItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public TextMeshProUGUI Label;

	public Image Image;

	public RectTransform ImageRectTransform;

	public void Init(StoryboardElement storyboardElement)
	{
		Label.gameObject.SetActive(storyboardElement.Type == StoryboardElementType.Text);
		if (storyboardElement.Type == StoryboardElementType.Text)
		{
			Label.text = TranslationManager.Get("Storyboards_" + storyboardElement.Text);
			Label.color = storyboardElement.TextColor;
			Label.alignment = storyboardElement.TextAlignment;
			Label.fontSize = storyboardElement.TextSize;
			Label.fontSizeMax = storyboardElement.TextSize;
		}
		Image.gameObject.SetActive(storyboardElement.Type == StoryboardElementType.Image);
		if (storyboardElement.Type == StoryboardElementType.Image)
		{
			Image.sprite = AssetManager.Instance.GetSprite(storyboardElement.Image);
			Image.preserveAspect = true;
			Image.SetNativeSize();
			ImageRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			ImageRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			ImageRectTransform.anchoredPosition = storyboardElement.Offset;
			ImageRectTransform.localScale = new Vector3(storyboardElement.Scale, storyboardElement.Scale, 1f);
		}
	}
}
