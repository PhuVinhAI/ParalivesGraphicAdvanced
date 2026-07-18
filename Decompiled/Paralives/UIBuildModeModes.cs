using UnityEngine;
using UnityEngine.UI;

public class UIBuildModeModes : UIWindow
{
	[Header("References")]
	public TranslatedText CurrentModeNameLabel;

	public RectTransform HorizontalLayout;

	private string _previousLabel;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Player player = base.PlayerOwner.Player;
		GameStates state = player.State;
		if (!player.IsInModeAllowingUIBuildModeModes())
		{
			Hide();
			return;
		}
		string text = "";
		if (state == GameStates.Terrain)
		{
			text = $"{player.CurrentTerrainTool}";
			if (player.CurrentTerrainTool == TerrainTools.Height)
			{
				text = $"{text}_{player.CurrentTerrainHeightTool}";
			}
		}
		if (state == GameStates.Painting)
		{
			text = $"{player.PaintCategory}";
		}
		if (state == GameStates.PlaceSegment)
		{
			text = $"{player.CurrentSegmentType}";
			if (player.CurrentSegmentType == SegmentTypes.Wall)
			{
				text = $"{player.CurrentWallHeightType}";
			}
		}
		CurrentModeNameLabel.Key = $"UIBuildModeModes_{state}{text}";
		if (CurrentModeNameLabel.Key != _previousLabel)
		{
			_previousLabel = CurrentModeNameLabel.Key;
			LayoutRebuilder.ForceRebuildLayoutImmediate(HorizontalLayout);
		}
	}

	public void CloseClicked()
	{
		base.PlayerOwner.Player.BuildModeCatalogueBack();
		base.PlayerOwner.Player.State = GameStates.BuildMode;
		UI.Get<UITooltipBuildModeCatalogItem>().Hide();
	}
}
