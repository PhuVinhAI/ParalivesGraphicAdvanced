using Unity.Mathematics;

public class UIFieldToggle : UIField
{
	public override void SetValue(object fieldObject)
	{
		if (base.FieldType == typeof(bool))
		{
			UIFieldGameObject.Toggle1.SetIsOnWithoutNotify((bool)fieldObject);
			if ((bool)UIFieldGameObject.ParaToggle1ForPlayersVersion)
			{
				UIFieldGameObject.ParaToggle1ForPlayersVersion.IsOn = (bool)fieldObject;
			}
		}
		else if (base.FieldType == typeof(bool2))
		{
			bool2 bool5 = (bool2)fieldObject;
			UIFieldGameObject.Toggle1.SetIsOnWithoutNotify(bool5.x);
			UIFieldGameObject.Toggle2.SetIsOnWithoutNotify(bool5.y);
		}
		else if (base.FieldType == typeof(bool3))
		{
			bool3 bool6 = (bool3)fieldObject;
			UIFieldGameObject.Toggle1.SetIsOnWithoutNotify(bool6.x);
			UIFieldGameObject.Toggle2.SetIsOnWithoutNotify(bool6.y);
			UIFieldGameObject.Toggle3.SetIsOnWithoutNotify(bool6.z);
		}
		else if (base.FieldType == typeof(bool4))
		{
			bool4 bool7 = (bool4)fieldObject;
			UIFieldGameObject.Toggle1.SetIsOnWithoutNotify(bool7.x);
			UIFieldGameObject.Toggle2.SetIsOnWithoutNotify(bool7.y);
			UIFieldGameObject.Toggle3.SetIsOnWithoutNotify(bool7.z);
			UIFieldGameObject.Toggle4.SetIsOnWithoutNotify(bool7.w);
		}
	}

	public override void OnEndEdit()
	{
		if (base.FieldType == typeof(bool))
		{
			SetFieldValue((UIFieldGameObject.ParaToggle1ForPlayersVersion != null) ? (!UIFieldGameObject.ParaToggle1ForPlayersVersion.IsOn) : UIFieldGameObject.Toggle1.isOn);
		}
		else if (base.FieldType == typeof(bool2))
		{
			SetFieldValue(new bool2(UIFieldGameObject.Toggle1.isOn, UIFieldGameObject.Toggle2.isOn));
		}
		else if (base.FieldType == typeof(bool3))
		{
			SetFieldValue(new bool3(UIFieldGameObject.Toggle1.isOn, UIFieldGameObject.Toggle2.isOn, UIFieldGameObject.Toggle3.isOn));
		}
		else if (base.FieldType == typeof(bool4))
		{
			SetFieldValue(new bool4(UIFieldGameObject.Toggle1.isOn, UIFieldGameObject.Toggle2.isOn, UIFieldGameObject.Toggle3.isOn, UIFieldGameObject.Toggle4.isOn));
		}
	}

	public override void Init()
	{
		if ((bool)UIFieldGameObject.Toggle1)
		{
			UIFieldGameObject.Toggle1.interactable = !base.HasDisableInspectorEditionAttribute;
		}
		if ((bool)UIFieldGameObject.Toggle2)
		{
			UIFieldGameObject.Toggle2.interactable = !base.HasDisableInspectorEditionAttribute;
		}
		if ((bool)UIFieldGameObject.Toggle3)
		{
			UIFieldGameObject.Toggle3.interactable = !base.HasDisableInspectorEditionAttribute;
		}
		if ((bool)UIFieldGameObject.Toggle4)
		{
			UIFieldGameObject.Toggle4.interactable = !base.HasDisableInspectorEditionAttribute;
		}
	}
}
