using System;
using TMPro;
using UnityEngine;

public class UIFormItem : UIListItemBase
{
	public RectTransform RectTransform;

	public TranslatedText Label;

	public TMP_InputField InputField;

	private UIForm _uiForm;

	private UIFormItemData _formItemData;

	public int FieldIndex { get; set; } = -1;

	public void Init(UIForm uiForm, UIFormItemData formItemData, int fieldIndex, float defaultRectTransformHeight)
	{
		_uiForm = uiForm;
		_formItemData = formItemData;
		FieldIndex = fieldIndex;
		Label.Key = formItemData.LabelKey;
		InputField.text = formItemData.InputFieldText;
		InputField.contentType = formItemData.ContentType;
		InputField.readOnly = formItemData.ReadOnly;
		InputField.lineType = (formItemData.Multiline ? TMP_InputField.LineType.MultiLineNewline : TMP_InputField.LineType.SingleLine);
		RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, formItemData.Multiline ? (defaultRectTransformHeight * 1.77f) : defaultRectTransformHeight);
		InputField.characterLimit = formItemData.CharacterLimit;
	}

	public void OnValidateInputField()
	{
		if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return))
		{
			DoValidate(fromButton: false);
		}
	}

	public void DoValidate(bool fromButton)
	{
		string text = InputField.text;
		while (text.CustomEndsWith(Environment.NewLine))
		{
			text = text.Substring(0, text.Length - Environment.NewLine.Length);
		}
		while (text.CustomEndsWith("\\n"))
		{
			text = text.Substring(0, text.Length - "\\n".Length);
		}
		while (text.CustomEndsWith("\n") || text.CustomEndsWith("\v"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		_formItemData.Callback(_uiForm, FieldIndex, text, fromButton);
	}
}
