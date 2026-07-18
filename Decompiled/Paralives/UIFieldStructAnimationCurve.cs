public class UIFieldStructAnimationCurve : UIFieldStruct
{
	private ParaAnimationCurve _paraAnimationCurve;

	private bool IsCurveValid
	{
		get
		{
			if (_paraAnimationCurve != null && _paraAnimationCurve.Keys != null)
			{
				return _paraAnimationCurve.Keys.Length >= 2;
			}
			return false;
		}
	}

	public override void SetValue(object fieldObject)
	{
		base.SetValue(fieldObject);
		if (fieldObject == null)
		{
			fieldObject = new ParaAnimationCurve();
			SetFieldValue(fieldObject);
		}
		_paraAnimationCurve = fieldObject as ParaAnimationCurve;
		if (base.IsUnfolded && _paraAnimationCurve != null)
		{
			_paraAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
		UIFieldGameObject.WidgetAnimationCurveGraphView.gameObject.SetActive(IsCurveValid);
		UIFieldGameObject.ButtonAction.gameObject.SetActive(!IsCurveValid);
		if (IsCurveValid)
		{
			UIFieldGameObject.WidgetAnimationCurveGraphView.ParaAnimationCurve = _paraAnimationCurve;
			UIFieldGameObject.WidgetAnimationCurveGraphView.SetViewBoundsToAnimationCurveBounds();
		}
	}

	public override void OnActionButtonClicked()
	{
		if (!IsCurveValid)
		{
			_paraAnimationCurve = new ParaAnimationCurve();
			SetFieldValue(_paraAnimationCurve);
		}
		UI.Get<UIWidgetAnimationCurveEditionWindow>().Show(_paraAnimationCurve, base.ComponentVisual.GetAdHocSettingAPISetter<ParaAnimationCurveSetter>(base.ObjectHierarchy), UIFieldGameObject.RectTransform);
	}
}
