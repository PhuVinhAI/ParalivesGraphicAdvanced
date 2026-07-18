using UnityEngine.UI;

public class UIFeedbackReportImageItem : UIListItemBase
{
	public RawImage ImageScreenshot;

	public TooltipOpenerSimple TooltipOpenerSimple;

	private UIFeedbackReport _uiFeedbackReport;

	private UIFeedbackReportScreenshotData _data;

	public void Init(UIFeedbackReport uiFeedbackReport, UIFeedbackReportScreenshotData data)
	{
		_uiFeedbackReport = uiFeedbackReport;
		_data = data;
		ImageScreenshot.texture = data.Texture;
		TooltipOpenerSimple.TextToShow = ((data.Description == "") ? "No description (click to add one)" : data.Description);
	}

	public void OnEditScreenshotDescriptionClicked()
	{
		UI.Get<UIForm>(_uiFeedbackReport.PlayerOwnerIndex).Show("Edit screenshot description", new UIFormItemData
		{
			LabelKey = "Screenshot description",
			InputFieldText = _data.Description,
			SetAction = OnValidateScreenshotDescription,
			Multiline = true,
			CharacterLimit = 2000
		});
	}

	private void OnValidateScreenshotDescription(int inputFieldIndex, string newValue)
	{
		_data.Description = newValue;
	}

	public void OnDeleteScreenshotClicked()
	{
		_uiFeedbackReport.OnDeleteScreenshotClicked(_data);
	}
}
