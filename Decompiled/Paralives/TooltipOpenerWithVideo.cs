using UnityEngine;
using UnityEngine.Video;

public class TooltipOpenerWithVideo : TooltipOpenerBase
{
	public string TranslationKeyOfTextToShow;

	public VideoClip Video;

	private string[] _translationParameters;

	protected override void OnShowTooltip()
	{
		if (TranslationKeyOfTextToShow != null && TranslationKeyOfTextToShow.Length != 0)
		{
			if (GetPlayerOwnerIndex(out var playerIndex))
			{
				UI.Get<UITooltipWithVideo>(playerIndex).Show(GetComponent<RectTransform>(), Video, TranslationKeyOfTextToShow, _translationParameters);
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
			UI.GetOrNull<UITooltipWithVideo>(playerIndex)?.Hide();
		}
	}

	public void SetTranslationParameters(params string[] parameters)
	{
		_translationParameters = parameters;
	}
}
