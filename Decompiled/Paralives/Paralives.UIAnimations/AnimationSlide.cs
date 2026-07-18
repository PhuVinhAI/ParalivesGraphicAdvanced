using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationSlide : AnimationInOut
{
	[HideInInspector]
	public SlideInfo SlideInInfo;

	[HideInInspector]
	public bool UseDifferentSlideOutPosition;

	[HideInInspector]
	public SlideInfo SlideOutInfo;

	private Vector3 _defaultPosition;

	private Vector3 _startPositionIn;

	private Vector3 _startPositionOut;

	private Vector3 _leftOffscreenPosition;

	private Vector3 _topOffscreenPosition;

	private Vector3 _rightOffscreenPosition;

	private Vector3 _bottomOffscreenPosition;

	public override void Init()
	{
		_defaultPosition = GetTarget<RectTransform>().anchoredPosition;
		RefreshOffScreenPositions();
	}

	private void RefreshOffScreenPositions()
	{
		RectTransform target = GetTarget<RectTransform>();
		Canvas componentInParent = target.GetComponentInParent<Canvas>();
		if (!(componentInParent == null))
		{
			RectTransform component = componentInParent.GetComponent<RectTransform>();
			RectTransform component2 = target.GetComponent<RectTransform>();
			Vector3[] array = new Vector3[4];
			component.GetWorldCorners(array);
			Rect rect = new Rect(array[0].x, array[0].y, array[2].x - array[1].x, array[1].y - array[0].y);
			Vector3[] array2 = new Vector3[4];
			component2.GetWorldCorners(array2);
			Rect rect2 = new Rect(array2[0].x, array2[0].y, array2[2].x - array2[1].x, array2[1].y - array2[0].y);
			_rightOffscreenPosition = componentInParent.transform.InverseTransformPoint(target.anchoredPosition + new Vector2(rect.x + rect.width - rect2.x, 0f));
			_leftOffscreenPosition = componentInParent.transform.InverseTransformPoint(target.anchoredPosition + new Vector2(0f - (rect2.x - rect.x) - rect2.width, 0f));
			_topOffscreenPosition = componentInParent.transform.InverseTransformPoint(target.anchoredPosition + new Vector2(0f, rect.y + rect.height - rect2.y));
			_bottomOffscreenPosition = componentInParent.transform.InverseTransformPoint(target.anchoredPosition + new Vector2(0f, 0f - (rect2.y - rect.y) - rect2.height));
		}
	}

	public override void OnStart()
	{
		base.OnStart();
		RefreshSlidePosition(base.IsIn);
	}

	private void RefreshSlidePosition(bool inTransition)
	{
		Vector3 vector = Vector3.zero;
		SlideInfo slideInfo = (inTransition ? SlideInInfo : SlideOutInfo);
		if (slideInfo.SlideDirection == SlideInfo.SlideType.Custom)
		{
			vector = _defaultPosition + slideInfo.Offset;
		}
		else if (slideInfo.SlideDirection == SlideInfo.SlideType.Left)
		{
			vector = _leftOffscreenPosition;
		}
		else if (slideInfo.SlideDirection == SlideInfo.SlideType.Right)
		{
			vector = _rightOffscreenPosition;
		}
		else if (slideInfo.SlideDirection == SlideInfo.SlideType.Bottom)
		{
			vector = _bottomOffscreenPosition;
		}
		else if (slideInfo.SlideDirection == SlideInfo.SlideType.Top)
		{
			vector = _topOffscreenPosition;
		}
		if (inTransition)
		{
			_startPositionIn = vector;
		}
		else
		{
			_startPositionOut = vector;
		}
	}

	protected override void UpdateAnimation()
	{
		Vector3 vector = ((base.IsIn || !UseDifferentSlideOutPosition) ? _startPositionIn : _startPositionOut);
		Vector3 vector2 = _defaultPosition;
		if ((base.IsIn ? SlideInInfo : SlideOutInfo).Invert)
		{
			vector2 = vector;
			vector = _defaultPosition;
		}
		GetTarget<RectTransform>().anchoredPosition = vector + base.AnimationProgress * (vector2 - vector);
	}

	public void SetDefaultPosition(Vector2 position)
	{
		GetTarget<RectTransform>().anchoredPosition = position;
		_defaultPosition = position;
		RefreshOffScreenPositions();
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		GetTarget<RectTransform>().anchoredPosition = _defaultPosition;
	}
}
