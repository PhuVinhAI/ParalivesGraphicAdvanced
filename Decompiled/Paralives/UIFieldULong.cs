using System.Globalization;

public class UIFieldULong : UIField
{
	public bool AutoGenerateGUID { get; set; }

	public override void SetValue(object fieldObject)
	{
		if (UIFieldGameObject.InputField1 != null && !UIFieldGameObject.InputField1.isFocused)
		{
			UIFieldGameObject.InputField1.text = ((ulong)fieldObject).ToString();
		}
		if (AutoGenerateGUID && (ulong)fieldObject == 0L)
		{
			SetFieldValue(AssetManager.GetNewGUID());
		}
		if (UIFieldGameObject.ButtonSearch != null)
		{
			UIFieldGameObject.ButtonSearch.SetActive(base.FieldName == "GUID" || AutoGenerateGUID);
		}
	}

	public override void OnEndEdit()
	{
		ulong num = ulong.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		SetFieldValue(num);
	}

	public override void Init()
	{
		if (UIFieldGameObject.InputField1 != null)
		{
			UIFieldGameObject.InputField1.readOnly = base.HasDisableInspectorEditionAttribute || AutoGenerateGUID;
		}
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		SettingSearchManager.Instance.CreateRequest(ulong.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture), UI.Get<UIControlPanel>(0).CurrentSettingOptionItem.DisplayName);
	}
}
