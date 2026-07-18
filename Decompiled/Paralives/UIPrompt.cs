using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPrompt : UIWindow
{
	[Header("References")]
	public TranslatedText LabelTitle;

	public TranslatedText LabelMessage;

	public Image ImageBackgroundIcon;

	public UIPromptButton UIPromptButtonModel;

	[Header("Background Icons")]
	public Sprite IconExit;

	public Sprite IconInfo;

	public Sprite IconError;

	private List<UIPromptButton> _buttons = new List<UIPromptButton>();

	public Action ActionOnClickOut { get; set; }

	public Action ActionOnHide { get; set; }

	public bool CanHideWithEscapeButton { get; set; } = true;

	public bool CanClick { get; set; }

	public void ShowOk(string title, string message, Action actionOK = null, ulong clickSoundOverride = 0uL)
	{
		Show(title, message, new UIPromptData
		{
			ButtonText = "UIPrompt_Ok",
			CallbackAction = actionOK,
			OverrideClickSound = clickSoundOverride
		});
	}

	public void ShowErrorOk(string message, Action actionOK = null, ulong clickSoundOverride = 0uL)
	{
		Show("UIPrompt_Error", message, new UIPromptData
		{
			ButtonText = "UIPrompt_Ok",
			CallbackAction = actionOK,
			OverrideClickSound = clickSoundOverride
		});
		ImageBackgroundIcon.sprite = IconError;
	}

	public void ShowOkCancel(string title, string message, Action actionOK, bool defaultIsOK = true, Action actionCancel = null, ulong okClickSoundOverride = 0uL, ulong cancelClickSoundOverride = 0uL)
	{
		Show(title, message, new UIPromptData
		{
			ButtonText = "UIPrompt_Ok",
			CallbackAction = actionOK,
			IsDefaultSelected = defaultIsOK,
			OverrideClickSound = okClickSoundOverride
		}, new UIPromptData
		{
			ButtonText = "UIPrompt_Cancel",
			CallbackAction = actionCancel,
			IsDefaultSelected = !defaultIsOK,
			OverrideClickSound = cancelClickSoundOverride
		});
	}

	public void ShowYesNo(string title, string message, Action actionYes, bool defaultIsYes = true, Action actionNo = null, ulong yesClickSoundOverride = 0uL, ulong noClickSoundOverride = 0uL)
	{
		Show(title, message, new UIPromptData
		{
			ButtonText = "UIPrompt_Yes",
			CallbackAction = actionYes,
			IsDefaultSelected = defaultIsYes,
			OverrideClickSound = yesClickSoundOverride
		}, new UIPromptData
		{
			ButtonText = "UIPrompt_No",
			CallbackAction = actionNo,
			IsDefaultSelected = !defaultIsYes,
			OverrideClickSound = noClickSoundOverride
		});
	}

	public void ShowSaveAndQuit(Action actionSaveAndQuit, Action actionJustQuit, ulong saveQuitClickSoundOverride = 0uL, ulong cancelClickSoundOverride = 0uL, ulong quitClickSoundOverride = 0uL)
	{
		Show("UIPrompt_Exit", "UIPrompt_SaveAndQuitQuestion", new UIPromptData
		{
			ButtonText = "UIPrompt_SaveAndQuit",
			CallbackAction = actionSaveAndQuit,
			OverrideClickSound = saveQuitClickSoundOverride
		}, new UIPromptData
		{
			ButtonText = "UIPrompt_Quit",
			CallbackAction = actionJustQuit,
			OverrideClickSound = quitClickSoundOverride
		}, new UIPromptData
		{
			ButtonText = "UIPrompt_Cancel",
			IsDefaultSelected = true,
			OverrideClickSound = cancelClickSoundOverride
		});
		ImageBackgroundIcon.sprite = IconExit;
	}

	public void Show(string title, string message, params UIPromptData[] buttons)
	{
		CanClick = true;
		UIPromptButtonModel.gameObject.SetActive(value: false);
		LabelTitle.Key = title;
		if (title == "")
		{
			LabelTitle.Text.text = "";
		}
		LabelMessage.Key = message;
		ImageBackgroundIcon.sprite = IconInfo;
		CreateButtons(buttons);
		Show();
	}

	private void CreateButtons(UIPromptData[] buttons)
	{
		foreach (UIPromptButton button2 in _buttons)
		{
			UnityEngine.Object.Destroy(button2.gameObject);
		}
		_buttons.Clear();
		foreach (UIPromptData button in buttons)
		{
			UIPromptButton uIPromptButton = UnityEngine.Object.Instantiate(UIPromptButtonModel, UIPromptButtonModel.transform.parent);
			uIPromptButton.gameObject.SetActive(value: true);
			uIPromptButton.Init(this, button);
			_buttons.Add(uIPromptButton);
		}
	}

	public void AddTitleParameters(string[] param)
	{
		LabelTitle.SetParameters(param);
	}

	public void AddMessageParameters(string[] param)
	{
		LabelMessage.SetParameters(param);
	}

	public void OnClickedOutOfPopup()
	{
		ActionOnClickOut?.Invoke();
	}

	public override void Back()
	{
		if (CanHideWithEscapeButton)
		{
			Hide();
		}
	}

	protected override void OnHide()
	{
		ActionOnHide?.Invoke();
	}
}
