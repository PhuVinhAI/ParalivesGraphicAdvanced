public class ChangeWallThicknessAction : UndoRedoAction
{
	public SegmentWallObject Wall;

	public bool HasIncreasedThickness;

	public override void Undo()
	{
		SetIncreasedThickness(-1);
	}

	public override void Redo()
	{
		SetIncreasedThickness(1);
	}

	private void SetIncreasedThickness(int multiplier)
	{
		int thickness = Wall.Thickness;
		int thickness2 = Wall.Thickness;
		thickness += multiplier * (HasIncreasedThickness ? 1 : (-1));
		Wall.Thickness = thickness;
		SystemManager.Instance.RegisterMessage(new MessageUpdateConnectItemOnSegment
		{
			PlayerIndex = base.PlayerIndex,
			SegmentToChange = Wall,
			NewThickness = thickness,
			OldThickness = thickness2
		});
		SegmentManager.Instance.DirtyMeshes.AddUnique(Wall);
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(Wall);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Wall);
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(Wall.LotPlacedOnGUID);
	}
}
