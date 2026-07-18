using TMPro;
using UnityEngine;

public class UIForm : UIWindow
{
	public delegate void UserClosedWindow();

	[Header("References")]
	public UIList UIList;

	public TranslatedText LabelTitle;

	private UIFormItemData[] _currentFormItems;

	private int inputFieldToSelect;

	public int FormItemCount => _currentFormItems.Length;

	public UserClosedWindow WindowClosedAction
	{
		set
		{
			ActionUserChangedInputField += value;
		}
	}

	public event UserClosedWindow ActionUserChangedInputField;

	public void Show(string titleKey, params UIFormItemData[] formItems)
	{
		_currentFormItems = formItems;
		LabelTitle.Key = titleKey;
		UIList.DeactivateAndPoolAllItems();
		int num = 0;
		inputFieldToSelect = -1;
		UIFormItemData[] currentFormItems = _currentFormItems;
		foreach (UIFormItemData uIFormItemData in currentFormItems)
		{
			if (inputFieldToSelect == -1 && !uIFormItemData.ReadOnly)
			{
				inputFieldToSelect = num;
			}
			UIList.CreateItem<UIFormItem>().Init(this, uIFormItemData, num++, ((UIFormItem)UIList.ItemModel).RectTransform.sizeDelta.y);
		}
		Show();
	}

	protected override void InternalOnShowOneFrameLater()
	{
		base.InternalOnShowOneFrameLater();
		if (inputFieldToSelect > -1)
		{
			TMP_InputField inputField = ((UIFormItem)UIList.CurrentItems[inputFieldToSelect]).InputField;
			inputField.Select();
			inputField.ActivateInputField();
			inputField.caretPosition = inputField.text.Length;
		}
	}

	public void ConfirmPressed()
	{
		foreach (UIFormItem currentItem in UIList.CurrentItems)
		{
			currentItem.DoValidate(fromButton: true);
		}
	}

	public override void Back()
	{
		Hide();
	}
}
