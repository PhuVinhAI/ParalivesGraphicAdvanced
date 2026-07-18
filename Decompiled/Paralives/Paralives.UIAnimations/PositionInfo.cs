using System;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class PositionInfo
{
	public enum PositionType
	{
		Transform,
		CustomPosition,
		DefaultPosition
	}

	public PositionType Position;

	public Transform TransformPosition;

	public Vector3 CustomPosition;

	public bool WorldPosition;
}
