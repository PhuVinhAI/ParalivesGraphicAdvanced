using UnityEngine;

public class TooltipOpenerWithImage : TooltipOpenerBase
{
	public string TranslationKeyOfTextToShow;

	public Sprite TooltipSprite;

	private string[] _translationParameters;

	protected override void OnShowTooltip()
	{
		if (TranslationKeyOfTextToShow != null && TranslationKeyOfTextToShow.Length != 0)
		{
			if (GetPlayerOwnerIndex(out var playerIndex))
			{
				UI.Get<UITooltipWithImage>(playerIndex).Show(GetComponent<RectTransform>(), TooltipSprite, TranslationKeyOfTextToShow, _translationParameters);
			}
			else
			{
				Debug.Log("Could not open tooltip with TooltipOpenerWithVideo because a parent UIWindow could not be found.");
			}
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipWithImage>(playerIndex)?.Hide();
		}
	}

	public void SetTranslationParameters(params string[] parameters)
	{
		_translationParameters = parameters;
	}
}
