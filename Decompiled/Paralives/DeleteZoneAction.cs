using System.Collections.Generic;
using UnityEngine;

public class DeleteZoneAction : UndoRedoAction
{
	public List<NodeObject> Nodes;

	public List<(int height, Color[] colors, ulong surfaceGUID, float floorOrientation, bool isCeiling, bool active, List<ItemObjectRoot> itemsOnThis)> Platforms;

	public DeleteZoneAction()
	{
	}

	public DeleteZoneAction(int playerIndex)
	{
		SetPlayerIndex(playerIndex);
	}

	public override void Undo()
	{
		BuildModeRefreshManager.ZonesToRestore.Add(this);
	}

	public override void Redo()
	{
	}
}
