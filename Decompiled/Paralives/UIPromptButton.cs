using System;
using Setting;
using UnityEngine;

public class UIPromptButton : MonoBehaviour
{
	public TranslatedText LabelButtonText;

	private UIPrompt _uiPrompt;

	private Action _callback;

	private ulong _clickSound;

	public void Init(UIPrompt uiPrompt, UIPromptData button)
	{
		_uiPrompt = uiPrompt;
		_callback = button.CallbackAction;
		_clickSound = ((button.OverrideClickSound != 0) ? button.OverrideClickSound : Settings.Get<Audio>().General.AudioPopupClose);
		GetComponent<ParaButton>().IsFirstFocused = button.IsDefaultSelected;
		LabelButtonText.Key = button.ButtonText;
	}

	public void OnClick()
	{
		if (_uiPrompt.CanClick)
		{
			_uiPrompt.CanClick = false;
			_clickSound.Play();
			_uiPrompt.Hide();
			_callback?.Invoke();
		}
	}
}
