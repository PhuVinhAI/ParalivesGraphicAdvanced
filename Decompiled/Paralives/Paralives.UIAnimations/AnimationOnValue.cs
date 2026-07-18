using System;
using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationOnValue : AnimationInOut
{
	[HideInInspector]
	public TargetValue TargetValue;

	[HideInInspector]
	public ValueAnimationInfo ValueInInfo;

	[HideInInspector]
	public bool UseDifferentValueOutPosition;

	[HideInInspector]
	public ValueAnimationInfo ValueOutInfo;

	private object _defaultValue;

	private object _startValue;

	private object _endValue;

	public override void Init()
	{
		_defaultValue = TargetValue.GetValue();
	}

	public override void OnStart()
	{
		base.OnStart();
		Type targetValueType = TargetValue.GetTargetValueType();
		if (base.IsIn || !UseDifferentValueOutPosition)
		{
			_startValue = (ValueInInfo.StartValue.UseDefaultValue ? _defaultValue : ValueInInfo.StartValue.GetValue(targetValueType));
			_endValue = (ValueInInfo.EndValue.UseDefaultValue ? _defaultValue : ValueInInfo.EndValue.GetValue(targetValueType));
		}
		else
		{
			_startValue = (ValueOutInfo.StartValue.UseDefaultValue ? _defaultValue : ValueOutInfo.StartValue.GetValue(targetValueType));
			_endValue = (ValueOutInfo.EndValue.UseDefaultValue ? _defaultValue : ValueOutInfo.EndValue.GetValue(targetValueType));
		}
	}

	protected override void UpdateAnimation()
	{
		if (_defaultValue is float)
		{
			float num = (float)_startValue;
			float num2 = (float)_endValue;
			float num3 = num + base.AnimationProgress * (num2 - num);
			TargetValue.SetValue(num3);
		}
		else if (_defaultValue is int)
		{
			int num4 = (int)_startValue;
			int num5 = (int)_endValue;
			int num6 = Mathf.FloorToInt((float)num4 + base.AnimationProgress * ((float)num5 - (float)num4));
			TargetValue.SetValue(num6);
		}
		else if (_defaultValue is Vector2)
		{
			Vector2 vector = (Vector2)_startValue;
			Vector2 vector2 = (Vector2)_endValue;
			Vector2 vector3 = new Vector2(vector.x + base.AnimationProgress * (vector2.x - vector.x), vector.y + base.AnimationProgress * (vector2.y - vector.y));
			TargetValue.SetValue(vector3);
		}
		else if (_defaultValue is Vector3)
		{
			Vector3 vector4 = (Vector3)_startValue;
			Vector3 vector5 = (Vector3)_endValue;
			Vector3 vector6 = new Vector3(vector4.x + base.AnimationProgress * (vector5.x - vector4.x), vector4.y + base.AnimationProgress * (vector5.y - vector4.y), vector4.z + base.AnimationProgress * (vector5.z - vector4.z));
			TargetValue.SetValue(vector6);
		}
		else if (_defaultValue is Rect)
		{
			Rect rect = (Rect)_startValue;
			Rect rect2 = (Rect)_endValue;
			Rect rect3 = new Rect(rect.x + base.AnimationProgress * (rect2.x - rect.x), rect.y + base.AnimationProgress * (rect2.y - rect.y), rect.width + base.AnimationProgress * (rect2.width - rect.width), rect.height + base.AnimationProgress * (rect2.height - rect.height));
			TargetValue.SetValue(rect3);
		}
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		TargetValue.SetValue(_defaultValue);
	}
}
