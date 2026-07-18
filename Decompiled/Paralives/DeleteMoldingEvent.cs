using System.Collections.Generic;

public class DeleteMoldingEvent : ParaMessageSystem<MessageDeleteMolding>
{
	public override void UpdateMessage(MessageDeleteMolding message)
	{
		MoldingObject moldingToDelete = message.MoldingToDelete;
		List<MoldingObject> list = new List<MoldingObject>();
		SegmentWallSectionObject wallSection = message.MoldingToDelete.WallSection;
		List<MoldingData> list2 = new List<MoldingData>();
		List<MoldingData> list3 = new List<MoldingData>();
		foreach (MoldingObject molding in wallSection.Moldings)
		{
			list2.Add(molding.Data);
			if (molding == moldingToDelete)
			{
				MoldingManager.Instance.DestroyMolding(molding);
			}
			else
			{
				list.Add(molding);
			}
		}
		wallSection.Moldings.Clear();
		foreach (MoldingObject item in list)
		{
			list3.Add(item.Data);
			wallSection.Moldings.Add(item);
		}
		UndoRedoManager.Instance.AddAction(new DeleteMoldingsAction
		{
			WallSection = wallSection,
			NewMoldings = list3,
			OldMoldings = list2,
			Nodes = new List<NodeObject>
			{
				wallSection.Wall.NodeA,
				wallSection.Wall.NodeB
			},
			StartHeight = wallSection.StartHeight
		}, message.PlayerIndex);
	}
}
