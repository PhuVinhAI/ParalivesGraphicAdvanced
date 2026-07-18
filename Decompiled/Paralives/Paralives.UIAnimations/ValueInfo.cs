using System;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class ValueInfo
{
	public bool UseDefaultValue;

	public float FloatValue;

	public int IntValue;

	public Vector2 Vector2Value;

	public Vector3 Vector3Value;

	public Rect RectValue;

	public object GetValue(Type type)
	{
		if (type == typeof(float))
		{
			return FloatValue;
		}
		if (type == typeof(int))
		{
			return IntValue;
		}
		if (type == typeof(Vector2))
		{
			return Vector2Value;
		}
		if (type == typeof(Vector3))
		{
			return Vector3Value;
		}
		if (type == typeof(Rect))
		{
			return RectValue;
		}
		return null;
	}
}
