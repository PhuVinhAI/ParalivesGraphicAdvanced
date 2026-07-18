using System;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class SlideInfo
{
	public enum SlideType
	{
		Custom,
		Left,
		Right,
		Top,
		Bottom
	}

	public SlideType SlideDirection;

	public Vector3 Offset;

	public bool Invert;
}
