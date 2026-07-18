using Unity.Mathematics;
using UnityEngine;

public class TooltipOpenerSimple : TooltipOpenerBase
{
	public string TextToShow;

	public string TranslationKeyOfTextToShow;

	private string[] _translationParameters;

	private float4 _baseParameters;

	private bool _hasBaseParameters;

	protected override void OnShowTooltip()
	{
		string text = ((TranslationKeyOfTextToShow == null || TranslationKeyOfTextToShow.Length == 0) ? TextToShow : TranslationKeyOfTextToShow);
		if (text == null || text.Length == 0)
		{
			return;
		}
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipGenericSimple uITooltipGenericSimple = UI.Get<UITooltipGenericSimple>(playerIndex);
			uITooltipGenericSimple.TooltipOpener = this;
			if (_hasBaseParameters)
			{
				uITooltipGenericSimple.Show(GetComponent<RectTransform>(), text, _baseParameters, _translationParameters);
			}
			else
			{
				uITooltipGenericSimple.Show(GetComponent<RectTransform>(), text, _translationParameters);
			}
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerSimple because a parent UIWindow could not be found.");
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipGenericSimple orNull = UI.GetOrNull<UITooltipGenericSimple>(playerIndex);
			if (orNull != null)
			{
				orNull.TooltipOpener = null;
				orNull.Hide();
			}
		}
	}

	public void SetTranslationParameters(params string[] parameters)
	{
		_hasBaseParameters = false;
		_translationParameters = parameters;
	}

	public void SetTranslationParameters(float4 parameters, params string[] extraParameters)
	{
		_hasBaseParameters = true;
		_baseParameters = parameters;
		_translationParameters = extraParameters;
	}

	public void RefreshTooltip()
	{
		string text = ((TranslationKeyOfTextToShow == null || TranslationKeyOfTextToShow.Length == 0) ? TextToShow : TranslationKeyOfTextToShow);
		if (text != null && text.Length != 0 && GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipGenericSimple orNull = UI.GetOrNull<UITooltipGenericSimple>(playerIndex);
			if (orNull != null && orNull.TooltipOpener == this)
			{
				orNull.UpdateText(text);
			}
		}
	}
}
