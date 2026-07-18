using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Paralives.UIAnimations;

public class AnimationFade : AnimationInOut
{
	[HideInInspector]
	public float FromAlpha;

	[HideInInspector]
	public float ToAlpha = 1f;

	[HideInInspector]
	public bool UseDifferentOutAlpha;

	[HideInInspector]
	public float ExitAlpha;

	private float _defaultAlpha;

	public override void Init()
	{
		_defaultAlpha = GetAlpha();
	}

	protected override void UpdateAnimation()
	{
		float num = ((!base.IsIn && UseDifferentOutAlpha) ? ExitAlpha : FromAlpha);
		float alpha = num + base.AnimationProgress * (ToAlpha - num);
		SetAlpha(alpha);
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		SetAlpha(_defaultAlpha);
	}

	private float GetAlpha()
	{
		switch ((AlphaTargetTypes)TargetType)
		{
		case AlphaTargetTypes.CanvasGroup:
			return GetTarget<CanvasGroup>().alpha;
		case AlphaTargetTypes.Image:
			return GetTarget<Image>().color.a;
		case AlphaTargetTypes.SpriteRenderer:
			return GetTarget<SpriteRenderer>().color.a;
		case AlphaTargetTypes.TextMeshProUI:
		case AlphaTargetTypes.TextMeshPro:
			return GetTarget<TMP_Text>().color.a;
		case AlphaTargetTypes.Text:
			return GetTarget<Text>().color.a;
		case AlphaTargetTypes.TextMesh:
			return GetTarget<TextMesh>().color.a;
		default:
			return 1f;
		}
	}

	private void SetAlpha(float alpha)
	{
		switch ((AlphaTargetTypes)TargetType)
		{
		case AlphaTargetTypes.CanvasGroup:
			GetTarget<CanvasGroup>().alpha = alpha;
			break;
		case AlphaTargetTypes.Image:
		{
			Image target5 = GetTarget<Image>();
			target5.color = new Color(target5.color.r, target5.color.g, target5.color.b, alpha);
			break;
		}
		case AlphaTargetTypes.SpriteRenderer:
		{
			SpriteRenderer target4 = GetTarget<SpriteRenderer>();
			target4.color = new Color(target4.color.r, target4.color.g, target4.color.b, alpha);
			break;
		}
		case AlphaTargetTypes.TextMeshProUI:
		case AlphaTargetTypes.TextMeshPro:
		{
			TMP_Text target3 = GetTarget<TMP_Text>();
			target3.color = new Color(target3.color.r, target3.color.g, target3.color.b, alpha);
			break;
		}
		case AlphaTargetTypes.Text:
		{
			Text target2 = GetTarget<Text>();
			target2.color = new Color(target2.color.r, target2.color.g, target2.color.b, alpha);
			break;
		}
		case AlphaTargetTypes.TextMesh:
		{
			TextMesh target = GetTarget<TextMesh>();
			target.color = new Color(target.color.r, target.color.g, target.color.b, alpha);
			break;
		}
		}
	}
}
