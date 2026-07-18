using System.Collections.Generic;

public class CreateMoldingAction : UndoRedoAction
{
	public SegmentWallSectionObject WallSection;

	public List<MoldingData> OldMoldings;

	public List<MoldingData> NewMoldings;

	public List<NodeObject> Nodes;

	public int StartHeight;

	public bool IsSideA;

	public override void Undo()
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, StartHeight);
		}
		SetMoldings(OldMoldings);
	}

	public override void Redo()
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, StartHeight);
		}
		SetMoldings(NewMoldings);
	}

	private void SetMoldings(List<MoldingData> moldings)
	{
		List<MoldingObject> list = new List<MoldingObject>();
		foreach (MoldingObject molding in WallSection.Moldings)
		{
			if ((!molding.Data.IsOnSideA || IsSideA) && (molding.Data.IsOnSideA || !IsSideA))
			{
				list.Add(molding);
				MoldingManager.Instance.DestroyMolding(molding);
			}
		}
		foreach (MoldingObject item in list)
		{
			WallSection.Moldings.Remove(item);
		}
		foreach (MoldingData molding2 in moldings)
		{
			MoldingManager.Instance.CreateMolding(WallSection, molding2);
		}
		SegmentManager.Instance.DirtyMeshes.AddUnique(WallSection.Wall);
	}
}
