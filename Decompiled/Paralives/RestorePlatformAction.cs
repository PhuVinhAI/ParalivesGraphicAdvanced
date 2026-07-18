using System.Collections.Generic;

public class RestorePlatformAction : UndoRedoAction
{
	public ZoneWallPlatformObject Platform;

	public List<NodeObject> Nodes;

	public int Height;

	public bool IsCeiling;

	public override void Undo()
	{
		TogglePlatform(setActive: false);
	}

	public override void Redo()
	{
		TogglePlatform(setActive: true);
	}

	private void TogglePlatform(bool setActive)
	{
		if (Platform == null)
		{
			Platform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, Height, IsCeiling);
		}
		Platform.gameObject.SetActive(setActive);
		Platform.UndersideRenderer.gameObject.SetActive(setActive);
		Platform.DisabledByUser = !setActive;
		PlayerManager.Instance.GetHybridPlayer(base.PlayerIndex).Player.PlatformSelected = null;
		ZoneManager.Instance.DirtyPlatformsMustDirtyLot = true;
		ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(Platform);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Platform.WallZone);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	public override string ToString()
	{
		return $"RestorePlatformAction(GameFrame:{base.GameFrame}, PlayerID:{base.PlayerIndex}, ActionID:{base.ActionID}, PlatformID:{Platform.InstanceID}, NodesCount:{Nodes.Count} )";
	}
}
