public class CreateItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public override void Undo()
	{
		RefreshHoles();
		Item.gameObject.SetActive(value: false);
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
		ItemManager.Instance.RefreshItemSlots(Item);
	}

	public override void Redo()
	{
		RefreshHoles();
		Item.gameObject.SetActive(value: true);
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
		ItemManager.Instance.RefreshItemSlots(Item);
	}

	private void RefreshHoles()
	{
		ItemHole hole = Item.Hole;
		if (!(hole == null))
		{
			if (Item.IsWallItem && hole.WallHole && Item.WallSectionPlacedOn != null)
			{
				RefreshWallOnSameFacade(Item.WallSectionPlacedOn);
			}
			if (hole.FloorHole)
			{
				ItemManager.Instance.RefreshFloorsInLotForItemHoles(Item);
			}
		}
	}

	public override void Cleanup()
	{
		ItemManager.Instance.DestroyItem(Item);
	}

	private void RefreshWallOnSameFacade(SegmentWallSectionObject wallSection)
	{
		SegmentManager instance = SegmentManager.Instance;
		instance.DirtyMeshes.AddUnique(wallSection.Wall);
		foreach (SegmentObject lotSegment in instance.GetLotSegments(Item.LotPlacedOnGUID))
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)lotSegment;
			if (segmentWallObject == wallSection.Wall || !lotSegment.isActiveAndEnabled || lotSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
			{
				if (instance.IsOnSameFacade(wallSection2, wallSection))
				{
					instance.DirtyMeshes.AddUnique(lotSegment);
				}
			}
		}
	}
}
