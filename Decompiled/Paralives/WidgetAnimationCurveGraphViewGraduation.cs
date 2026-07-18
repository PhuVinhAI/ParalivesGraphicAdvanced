using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WidgetAnimationCurveGraphViewGraduation : MonoBehaviour
{
	[Header("References")]
	public RectTransform RectTransform;

	public TextMeshProUGUI LabelGraduation;

	public Image ImageLine;

	public float DefaultAlpha;

	public void Init(bool isHorizontal, float value, float rangeStart, float rangeEnd, bool showText, float alphaMultiplier)
	{
		if (showText)
		{
			if (value < 1f)
			{
				value = (float)Math.Round(value * 1000f) / 1000f;
			}
			LabelGraduation.text = value.ToString();
		}
		else if (LabelGraduation.text.Length > 0)
		{
			LabelGraduation.text = "";
		}
		ImageLine.color = new Color(ImageLine.color.r, ImageLine.color.g, ImageLine.color.b, DefaultAlpha * alphaMultiplier);
		float num = Remap(value, rangeStart, rangeEnd, 0f, 1f);
		RectTransform.anchorMin = (isHorizontal ? new Vector2(num, 0f) : new Vector2(0f, num));
		RectTransform.anchorMax = (isHorizontal ? new Vector2(num, 1f) : new Vector2(1f, num));
		static float Remap(float num3, float from1, float to1, float from2, float to2)
		{
			float num2 = to1 - from1;
			if (num2 != 0f)
			{
				return (num3 - from1) / num2 * (to2 - from2) + from2;
			}
			return 0f;
		}
	}
}
