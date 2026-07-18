using UnityEngine;

public class UIWidgetAnimationCurveEditionWindow : UIWindow
{
	[Header("References")]
	public WidgetAnimationCurveGraphView WidgetAnimationCurveGraphView;

	public RectTransformPlacement PanelPlacement;

	public void Show(ParaAnimationCurve paraAnimationCurve, ParaAnimationCurveSetter animationCurveSetter, RectTransform rectTransformToPlacePanelNextTo)
	{
		if (rectTransformToPlacePanelNextTo != null)
		{
			PanelPlacement.Place(rectTransformToPlacePanelNextTo);
		}
		WidgetAnimationCurveGraphView.ParaAnimationCurve = paraAnimationCurve;
		WidgetAnimationCurveGraphView.ParaAnimationCurveSetter = animationCurveSetter;
		WidgetAnimationCurveGraphView.InitIfCurveIsInvalid();
		WidgetAnimationCurveGraphView.SetViewBoundsToAnimationCurveBounds();
		Show();
	}

	public override void Back()
	{
		if (!WidgetAnimationCurveGraphView.OnBack())
		{
			Hide();
		}
	}
}
