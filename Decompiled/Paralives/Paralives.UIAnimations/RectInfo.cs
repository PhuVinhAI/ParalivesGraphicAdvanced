using System;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class RectInfo
{
	public enum RectType
	{
		RectTransform,
		DefaultRect
	}

	public RectType Rect;

	public RectTransform TargetRectTransform;
}
