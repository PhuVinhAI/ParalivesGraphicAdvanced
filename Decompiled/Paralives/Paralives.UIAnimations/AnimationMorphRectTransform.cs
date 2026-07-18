using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationMorphRectTransform : AnimationInOut
{
	[HideInInspector]
	public MorphInfo MorphInInfo;

	[HideInInspector]
	public bool UseDifferentMorphOutPosition;

	[HideInInspector]
	public MorphInfo MorphOutInfo;

	private RectTransformValues _defaultValues;

	private RectTransformValues _currentStartValues;

	private RectTransformValues _currentEndValues;

	public override void Init()
	{
		_defaultValues = GetRectTransformValues(GetTarget<RectTransform>());
	}

	public override void OnStart()
	{
		base.OnStart();
		RefreshRectangles(base.IsIn);
	}

	private void RefreshRectangles(bool isIn)
	{
		RectInfo rectInfo = null;
		RectInfo rectInfo2 = null;
		if (isIn || !UseDifferentMorphOutPosition)
		{
			rectInfo = MorphInInfo.StartRect;
			rectInfo2 = MorphInInfo.EndRect;
		}
		else
		{
			rectInfo = MorphOutInfo.StartRect;
			rectInfo2 = MorphOutInfo.EndRect;
		}
		_currentStartValues = GetRectValuesFromRectInfo(rectInfo);
		_currentEndValues = GetRectValuesFromRectInfo(rectInfo2);
	}

	private RectTransformValues GetRectValuesFromRectInfo(RectInfo rectInfo)
	{
		if (rectInfo.Rect == RectInfo.RectType.RectTransform)
		{
			return GetRectTransformValues(rectInfo.TargetRectTransform);
		}
		return _defaultValues;
	}

	protected override void UpdateAnimation()
	{
		SetRectTransformValues(GetTarget<RectTransform>(), _currentStartValues, _currentEndValues, base.AnimationProgress);
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		SetRectTransformValues(GetTarget<RectTransform>(), _defaultValues, _defaultValues, 0f);
	}

	private RectTransformValues GetRectTransformValues(RectTransform rectTransform)
	{
		return new RectTransformValues
		{
			SizeDelta = rectTransform.sizeDelta,
			Position = rectTransform.position,
			AnchoredPosition = rectTransform.anchoredPosition,
			AnchorMin = rectTransform.anchorMin,
			AnchorMax = rectTransform.anchorMax
		};
	}

	private void SetRectTransformValues(RectTransform rectTransform, RectTransformValues startValues, RectTransformValues endValues, float progress)
	{
		rectTransform.sizeDelta = startValues.SizeDelta + progress * (endValues.SizeDelta - startValues.SizeDelta);
		rectTransform.position = startValues.Position + progress * (endValues.Position - startValues.Position);
		rectTransform.anchoredPosition = startValues.AnchoredPosition + progress * (endValues.AnchoredPosition - startValues.AnchoredPosition);
		rectTransform.anchorMin = startValues.AnchorMin + progress * (endValues.AnchorMin - startValues.AnchorMin);
		rectTransform.anchorMax = startValues.AnchorMax + progress * (endValues.AnchorMax - startValues.AnchorMax);
	}
}
