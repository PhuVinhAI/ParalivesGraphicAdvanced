using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class UIFeedbackReport : UIWindow
{
	[Header("References")]
	public TMP_InputField InputFieldMessage;

	public GameObject ButtonSend;

	public UIList UIListImages;

	public GameObject ButtonAddScreenshot;

	public CanvasGroup WindowCanvasGroup;

	public GameObject PanelAttachedLogStackTrace;

	public TextMeshProUGUI LabelAttachedLogStackTrace;

	public TooltipOpenerSimple TooltipAttachedLogStackTrace;

	private string _currentAttachedLogStackTrace;

	private List<UIFeedbackReportScreenshotData> _currentScreenshots = new List<UIFeedbackReportScreenshotData>();

	private void Update()
	{
		if (base.IsVisible)
		{
			RefreshImageList();
			PanelAttachedLogStackTrace.SetActive(_currentAttachedLogStackTrace != null);
		}
	}

	public void SendFeedbackReport()
	{
		ClearForm();
	}

	private void ClearForm()
	{
		InputFieldMessage.text = "";
		_currentAttachedLogStackTrace = null;
		_currentScreenshots.Clear();
	}

	private void RefreshImageList()
	{
		int index = 0;
		foreach (UIFeedbackReportScreenshotData currentScreenshot in _currentScreenshots)
		{
			UIListImages.GetItemAtIndex<UIFeedbackReportImageItem>(index++).Init(this, currentScreenshot);
		}
		UIListImages.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ButtonAddScreenshot.SetActive(_currentScreenshots.Count < 3);
		ButtonAddScreenshot.transform.SetAsLastSibling();
	}

	public void OnDeleteScreenshotClicked(UIFeedbackReportScreenshotData data)
	{
		_currentScreenshots.Remove(data);
	}

	public void AttachLogStackTrace(string logStackTrace)
	{
		_currentAttachedLogStackTrace = logStackTrace;
		LabelAttachedLogStackTrace.text = _currentAttachedLogStackTrace.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None)[0];
		TooltipAttachedLogStackTrace.TextToShow = _currentAttachedLogStackTrace;
	}

	public void OnButtonDeleteAttachedLogStackTraceClicked()
	{
		_currentAttachedLogStackTrace = null;
	}

	public void OnButtonAddImageClicked()
	{
		StartCoroutine(CaptureScreenshotRoutine());
	}

	private IEnumerator CaptureScreenshotRoutine()
	{
		WindowCanvasGroup.alpha = 0f;
		UITooltipGenericSimple uiTooltipGenericSimple = UI.GetOrNull<UITooltipGenericSimple>(base.PlayerOwnerIndex);
		if (uiTooltipGenericSimple != null)
		{
			uiTooltipGenericSimple.gameObject.SetActive(value: false);
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture(1);
		Texture2D texture2D2 = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
		texture2D2.SetPixels(texture2D.GetPixels());
		texture2D2.Apply();
		int2 int5 = new int2(1408, 792);
		if (texture2D2.width > int5.x || texture2D2.height > int5.y)
		{
			float a = (float)int5.x / (float)texture2D2.width;
			float b = (float)int5.y / (float)texture2D2.height;
			float num = Mathf.Min(a, b);
			texture2D2 = ImageService.Resize(texture2D2, Mathf.RoundToInt((float)texture2D2.width * num), Mathf.RoundToInt((float)texture2D2.height * num));
		}
		Vector3 position = PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.LookTarget.position;
		_currentScreenshots.Add(new UIFeedbackReportScreenshotData(texture2D2, position));
		WindowCanvasGroup.alpha = 1f;
		if (uiTooltipGenericSimple != null)
		{
			uiTooltipGenericSimple.gameObject.SetActive(value: true);
		}
	}

	public override void Back()
	{
		Hide();
	}
}
