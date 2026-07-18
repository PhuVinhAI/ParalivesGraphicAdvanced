using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIFieldStructBrainLogicLine : UIFieldStruct
{
	private RectTransform _labelRectTransform;

	private Image _background;

	private int _indentation;

	public override void Init()
	{
		base.Init();
		_background = UIFieldGameObject.GetComponent<Image>();
		_labelRectTransform = UIFieldGameObject.LabelFieldName.GetComponent<RectTransform>();
	}

	public override void SetValue(object fieldObject)
	{
		base.SetValue(fieldObject);
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		BrainLogicLine brainLogicLine = (BrainLogicLine)fieldObject;
		_indentation = brainLogicLine.Indentation;
		float num = (float)_indentation / (float)brainLogic.MaxIndentation;
		_background.color = Color.Lerp(brainLogic.MinColor, brainLogic.MaxColor, num);
		_labelRectTransform.offsetMin = new Vector2(35f + num * 100f, 0f);
	}
}
