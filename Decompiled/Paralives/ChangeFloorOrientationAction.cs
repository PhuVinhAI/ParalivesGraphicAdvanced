using System.Collections.Generic;

public class ChangeFloorOrientationAction : UndoRedoAction
{
	public ZoneWallPlatformObject Floor;

	public float OldOrientation;

	public float NewOrientation;

	public int Height;

	public List<NodeObject> Nodes;

	public override void Undo()
	{
		SetOrientation(OldOrientation);
	}

	public override void Redo()
	{
		if (Floor == null)
		{
			Floor = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, Height);
		}
		SetOrientation(NewOrientation);
	}

	private void SetOrientation(float orientation)
	{
		Floor.FloorOrientation = orientation;
		ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(Floor);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}
}
