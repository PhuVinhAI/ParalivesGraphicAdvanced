using System;
using UnityEngine;

public class TooltipOpenerSavedGameStats : TooltipOpenerBase
{
	public UILoadGameItem UILoadGameItem;

	public UILoadGameItemAutoSave UILoadGameItemAutoSave;

	protected override void OnShowTooltip()
	{
		AssetSavedGame assetSavedGame = ((UILoadGameItem != null) ? UILoadGameItem.AssetSavedGame : ((UILoadGameItemAutoSave != null) ? UILoadGameItemAutoSave.AssetSavedGame : null));
		if (assetSavedGame != null)
		{
			string text = "";
			text += UITooltipGenericSimple.FormatGenericSimpleTooltipTitle(TranslationManager.Get("UILoadGame_Stats"));
			text += Environment.NewLine;
			text += Environment.NewLine;
			float playtime = assetSavedGame.Playtime;
			text += TranslationManager.Get("UILoadGame_TotalPlaytime", FormatService.GetTime(playtime));
			text += Environment.NewLine;
			float elapsedSeconds = (float)TimeSpan.FromTicks(DateTime.UtcNow.Ticks - assetSavedGame.LastSaveTime).TotalSeconds;
			text = text + TranslationManager.Get("UILoadGame_LastPlayed") + " " + TranslationManager.Get("ElapsedTime_Ago", FormatService.GetElapsedTime(elapsedSeconds));
			UI.Get<UITooltipGenericSimple>(0).ShowWithoutKey(GetComponent<RectTransform>(), text);
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipGenericSimple>(playerIndex)?.Hide();
		}
	}
}
