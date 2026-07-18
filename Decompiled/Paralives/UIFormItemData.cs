using TMPro;
using UnityEngine;

public class UIFormItemData
{
	public delegate void UserChangedInputField(int inputFieldIndex, string newValue);

	public string LabelKey;

	public string InputFieldText;

	public TMP_InputField.ContentType ContentType;

	public bool ReadOnly;

	public bool Multiline;

	public int CharacterLimit;

	public UserChangedInputField SetAction
	{
		set
		{
			ActionUserChangedInputField += value;
		}
	}

	public event UserChangedInputField ActionUserChangedInputField;

	public void Callback(UIForm uiForm, int index, string newValue, bool fromButton)
	{
		bool flag = !fromButton && uiForm.FormItemCount == 1 && !Multiline;
		if (!flag || !Input.GetKeyDown(KeyCode.Escape))
		{
			this.ActionUserChangedInputField?.Invoke(index, newValue);
			if (flag || fromButton)
			{
				uiForm.Hide();
			}
		}
	}
}
