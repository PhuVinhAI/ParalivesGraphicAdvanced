using Setting;

public class UIBuildModeCatalogModes : ParaToggleGroup
{
	public ParaToggle[] Buttons;

	public BuildModeTagModes TagMode;

	public bool IsOnOff;

	private UIBuildModeCatalog _ui;

	public void Init(UIBuildModeCatalog ui)
	{
		_ui = ui;
	}

	private void Update()
	{
		int num = -1;
		if (TagMode == BuildModeTagModes.WallPainting)
		{
			num = (int)_ui.PlayerOwner.Player.PaintMode;
		}
		if (TagMode == BuildModeTagModes.FencePlacement)
		{
			num = ((_ui.PlayerOwner.Player.State == GameStates.ReplaceWallWithFence) ? 1 : 0);
		}
		if (TagMode == BuildModeTagModes.WallPlacement)
		{
			num = ((_ui.PlayerOwner.Player.WallPlacementMode != WallPlacementMode.Straight) ? 1 : 0);
			_ui.EarlyAccessWarningPanel.SetActive(_ui.PlayerOwner.Player.WallPlacementMode == WallPlacementMode.Curved);
			_ui.EarlyAccessWarningLabel.Key = "UIBannerEarlyAccessWarning_CurvedWalls";
		}
		if (TagMode == BuildModeTagModes.WallGrid)
		{
			num = ((!Settings.Get<Gameplay>().UsesWallGrid) ? 1 : 0);
		}
		for (int i = 0; i < Buttons.Length; i++)
		{
			Buttons[i].IsOn = num == i;
		}
	}

	public void OnClick(int index)
	{
		if (Buttons[index].IsOn && !IsOnOff)
		{
			return;
		}
		if (TagMode == BuildModeTagModes.WallPainting)
		{
			_ui.PlayerOwner.Player.PaintMode = (PaintMode)index;
		}
		if (TagMode == BuildModeTagModes.FencePlacement)
		{
			if (_ui.PlayerOwner.Player.SelectedFence == 0L)
			{
				_ui.ItemList.SetSelectFirst(select: true);
			}
			_ui.PlayerOwner.Player.ReplacingFenceMode = index == 1;
			_ui.PlayerOwner.Player.State = ((index != 1) ? GameStates.PlaceSegment : GameStates.ReplaceWallWithFence);
		}
		if (TagMode == BuildModeTagModes.WallPlacement)
		{
			_ui.PlayerOwner.Player.WallPlacementMode = (WallPlacementMode)index;
		}
		if (TagMode == BuildModeTagModes.WallGrid)
		{
			_ui.ToggleGrid();
		}
		if (TagMode == BuildModeTagModes.SpecialGrid)
		{
			_ui.RemoveSpecialGrid();
		}
	}
}
