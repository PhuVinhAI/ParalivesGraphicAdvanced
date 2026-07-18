using System.Collections.Generic;

public class DeletePlatformAction : UndoRedoAction
{
	public ZoneWallPlatformObject Platform;

	public List<NodeObject> Nodes;

	public int Height;

	public bool IsCeiling;

	public List<ItemObjectRoot> ItemsOnThis;

	public ZoneWallPlatformObject OldPlatform;

	public int OldHeight;

	public override void Undo()
	{
		TogglePlatform(setActive: true);
		if (ItemsOnThis == null)
		{
			return;
		}
		foreach (ItemObjectRoot itemsOnThi in ItemsOnThis)
		{
			itemsOnThi.FloorPlacedOn.ItemsOnThis.Remove(itemsOnThi);
			itemsOnThi.FloorPlacedOn = Platform;
			Platform.ItemsOnThis.Add(itemsOnThi);
		}
	}

	public override void Redo()
	{
		TogglePlatform(setActive: false);
		if (ItemsOnThis == null)
		{
			return;
		}
		if (OldPlatform == null)
		{
			OldPlatform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, OldHeight);
		}
		foreach (ItemObjectRoot itemsOnThi in ItemsOnThis)
		{
			itemsOnThi.FloorPlacedOn.ItemsOnThis.Remove(itemsOnThi);
			itemsOnThi.FloorPlacedOn = OldPlatform;
			OldPlatform.ItemsOnThis.Add(itemsOnThi);
		}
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
		return $"DeletePlatformAction(GameFrame:{base.GameFrame}, PlayerID:{base.PlayerIndex}, ActionID:{base.ActionID}, PlatformID:{Platform.InstanceID}, NodesCount:{Nodes.Count} )";
	}
}
