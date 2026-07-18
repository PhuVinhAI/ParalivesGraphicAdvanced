using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStorytellerPortrait : MonoBehaviour
{
	[Header("References")]
	public Image ImagePortrait;

	public UIContainer PanelSpeech;

	public TranslatedText TranslatedTextSpeech;

	public TextMeshProUGUI LabelSpeech;

	private void OnEnable()
	{
		RefreshStoryteller();
	}

	public void RefreshStoryteller(Storyteller storyteller = null)
	{
		if (storyteller == null)
		{
			storyteller = StorytellerManager.Instance.CurrentStoryteller;
		}
		StorytellerPortrait storytellerPortraitByGUID = StorytellerManager.Instance.GetStorytellerPortraitByGUID(storyteller.Portrait);
		if (storytellerPortraitByGUID != null)
		{
			ImagePortrait.sprite = AssetManager.Instance.GetSprite(storytellerPortraitByGUID.Portrait);
		}
	}
}
