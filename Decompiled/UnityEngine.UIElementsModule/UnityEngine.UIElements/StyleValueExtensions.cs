#define UNITY_ASSERTIONS
using System;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements;

internal static class StyleValueExtensions
{
	internal static StyleFloat ToStyleFloat(this StyleLength styleLength)
	{
		return new StyleFloat(styleLength.value.value, styleLength.keyword);
	}

	internal static StyleEnum<T> ToStyleEnum<T>(this StyleInt styleInt, T value) where T : struct, IConvertible
	{
		return new StyleEnum<T>(value, styleInt.keyword);
	}

	internal static StyleLength ToStyleLength(this StyleValue styleValue)
	{
		return new StyleLength(new Length(styleValue.number), styleValue.keyword);
	}

	internal static StyleFloat ToStyleFloat(this StyleValue styleValue)
	{
		return new StyleFloat(styleValue.number, styleValue.keyword);
	}

	internal static string DebugString<T>(this IStyleValue<T> styleValue)
	{
		return (styleValue.keyword != StyleKeyword.Undefined) ? $"{styleValue.keyword}" : $"{styleValue.value}";
	}

	internal static YogaValue ToYogaValue(this StyleLength styleValue)
	{
		if (styleValue.keyword == StyleKeyword.Auto)
		{
			return YogaValue.Auto();
		}
		if (styleValue.keyword == StyleKeyword.None)
		{
			return float.NaN;
		}
		Length value = styleValue.value;
		switch (value.unit)
		{
		case LengthUnit.Pixel:
			return YogaValue.Point(value.value);
		case LengthUnit.Percent:
			return YogaValue.Percent(value.value);
		default:
			Debug.LogAssertion($"Unexpected unit '{value.unit}'");
			return float.NaN;
		}
	}

	internal static StyleKeyword ToStyleKeyword(this StyleValueKeyword styleValueKeyword)
	{
		return styleValueKeyword switch
		{
			StyleValueKeyword.Auto => StyleKeyword.Auto, 
			StyleValueKeyword.None => StyleKeyword.None, 
			StyleValueKeyword.Initial => StyleKeyword.Initial, 
			_ => StyleKeyword.Undefined, 
		};
	}
}
