using System.Collections.Generic;

public class MovePlatformAction : UndoRedoAction
{
	public ZoneWallPlatformObject Platform;

	public int OldHeight;

	public int NewHeight;

	public List<NodeObject> Nodes;

	public override void Undo()
	{
		if (Platform == null)
		{
			Platform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, NewHeight);
		}
		SetPlatform(OldHeight);
	}

	public override void Redo()
	{
		if (Platform == null)
		{
			Platform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, OldHeight);
		}
		SetPlatform(NewHeight);
	}

	private void SetPlatform(int height)
	{
		Platform.Height = height;
		ZoneManager.Instance.DirtyPlatformsMustDirtyLot = true;
		ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(Platform);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Platform.WallZone);
	}
}
