using System.Collections.Generic;

public class DuplicateFloorAction : UndoRedoAction
{
	public ZoneWallPlatformObject OriginalPlatform;

	public List<NodeObject> Nodes;

	public List<SegmentObject> Segments;

	public List<ItemObjectRoot> Items;

	public List<DeleteZoneAction> DeleteZoneActions;

	public override void Undo()
	{
		SetObjects(active: false);
	}

	public override void Redo()
	{
		SetObjects(active: true);
		foreach (DeleteZoneAction deleteZoneAction in DeleteZoneActions)
		{
			BuildModeRefreshManager.ZonesToRestore.Add(deleteZoneAction);
		}
	}

	private void SetObjects(bool active)
	{
		foreach (NodeObject node in Nodes)
		{
			node.gameObject.SetActive(active);
		}
		foreach (SegmentObject segment in Segments)
		{
			segment.gameObject.SetActive(active);
		}
		foreach (ItemObjectRoot item in Items)
		{
			item.gameObject.SetActive(active);
		}
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}
}
