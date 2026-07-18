using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIPageElement : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransformVerticalLayout;

	[Header("Text")]
	public TranslatedText TranslatedText;

	[Header("Image")]
	public Image Image;

	[Header("Video")]
	public RawImage RawImageVideo;

	public VideoPlayer VideoPlayer;

	public RenderTexture[] PageVideoRenderTextures;

	[Header("Spacers and line")]
	public GameObject Spacer;

	public GameObject Line;

	[Header("Button")]
	public GameObject Button;

	public TranslatedText ButtonLabel;

	private PageElement _pageElement;

	private PageElement _lastPageElement;

	public void Init(UIPage uiPage, PageElement pageElement, Pages pagesSettings)
	{
		_pageElement = pageElement;
		bool flag = pageElement.Type == PageElementType.Text || ((pageElement.Type == PageElementType.Image || pageElement.Type == PageElementType.Video) && pageElement.HasTextLegend);
		TranslatedText.gameObject.SetActive(flag);
		if (flag)
		{
			TranslatedText.Key = pageElement.DisplayName;
			PageFontStyle pageFontStyle = ((pageElement.Type == PageElementType.Text) ? pagesSettings.GetFontStyleByGUID(pageElement.FontStyle) : pagesSettings.GetFontStyleByGUID(pagesSettings.DefaultImageLegendFontStyle));
			if (pageFontStyle == null)
			{
				pageFontStyle = pagesSettings.GetFontStyleByGUID(pagesSettings.DefaultFontStyle);
			}
			if (pageFontStyle != null)
			{
				TranslatedText.Text.fontSize = pageFontStyle.Size;
				TranslatedText.Text.color = pageFontStyle.Color;
				TranslatedText.Text.fontStyle = pageFontStyle.Style;
				TranslatedText.Text.alignment = pageFontStyle.TextAlignment;
			}
		}
		Image.gameObject.SetActive(pageElement.Type == PageElementType.Image);
		if (pageElement.Type == PageElementType.Image)
		{
			Image.sprite = AssetManager.Instance.GetSprite(pageElement.Image);
		}
		RawImageVideo.gameObject.SetActive(pageElement.Type == PageElementType.Video);
		if (pageElement.Type == PageElementType.Video)
		{
			int num = ++uiPage.LastUsedPageVideoRenderTextureIndex;
			if (num < PageVideoRenderTextures.Length)
			{
				RenderTexture renderTexture = PageVideoRenderTextures[num];
				VideoPlayer.targetTexture = renderTexture;
				RawImageVideo.texture = renderTexture;
			}
			VideoPlayer.clip = VideoReferences.Instance.GetVideo(pageElement.VideoReference);
		}
		Spacer.SetActive(pageElement.Type == PageElementType.Spacer);
		Line.SetActive(pageElement.Type == PageElementType.Line);
		Button.SetActive(pageElement.Type == PageElementType.Button);
		if (pageElement.Type == PageElementType.Button)
		{
			ButtonLabel.Key = pageElement.DisplayName;
		}
		if (_pageElement != _lastPageElement)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransformVerticalLayout);
			_lastPageElement = _pageElement;
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (_pageElement.Type == PageElementType.Button)
		{
			OutcomeManager.Instance.ProcessOutcome(_pageElement.ButtonOutcome, default(OutcomeData));
			if (_pageElement.ButtonOpensURL != null && _pageElement.ButtonOpensURL != string.Empty)
			{
				Application.OpenURL(_pageElement.ButtonOpensURL);
			}
			return;
		}
		TMP_Text text = TranslatedText.Text;
		int num = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, PlayerManager.Instance.HybridPlayer1.UICameraData.gameObject.GetComponent<Camera>());
		if (num != -1)
		{
			TMP_LinkInfo tMP_LinkInfo = text.textInfo.linkInfo[num];
			if (int.TryParse(tMP_LinkInfo.GetLinkID(), out var result) && _pageElement.LinkOutcomes != null && result < _pageElement.LinkOutcomes.Length)
			{
				OutcomeManager.Instance.ProcessOutcome(_pageElement.LinkOutcomes[result], default(OutcomeData));
			}
			else
			{
				Application.OpenURL(tMP_LinkInfo.GetLinkID());
			}
		}
	}
}
