using System.Collections.Generic;

public class DeleteMoldingsAction : UndoRedoAction
{
	public SegmentWallSectionObject WallSection;

	public List<MoldingData> OldMoldings;

	public List<MoldingData> NewMoldings;

	public List<NodeObject> Nodes;

	public int StartHeight;

	public override void Undo()
	{
		SetMoldings(OldMoldings);
	}

	public override void Redo()
	{
		SetMoldings(NewMoldings);
	}

	private void SetMoldings(List<MoldingData> moldings)
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, StartHeight);
		}
		foreach (MoldingObject molding in WallSection.Moldings)
		{
			MoldingManager.Instance.DestroyMolding(molding);
		}
		WallSection.Moldings.Clear();
		foreach (MoldingData molding2 in moldings)
		{
			MoldingManager.Instance.CreateMolding(WallSection, molding2);
		}
		SegmentManager.Instance.DirtyMeshes.AddUnique(WallSection.Wall);
	}
}
