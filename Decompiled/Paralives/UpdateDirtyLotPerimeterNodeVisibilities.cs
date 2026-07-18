public class UpdateDirtyLotPerimeterNodeVisibilities : ParaSystemBase
{
	public override void Update()
	{
		Player player = PlayerManager.Instance.Players[0];
		bool enabled = !player.IsInIntro && (player.State == GameStates.PlaceSegment || player.State == GameStates.Bulldozer) && player.IsEditingTown;
		foreach (NodeObject allNode in NodeManager.Instance.AllNodes)
		{
			if (allNode.SegmentType == SegmentTypes.LotPerimeter)
			{
				bool flag = allNode.ConnectedSegments.Count > 0;
				allNode.gameObject.SetActive(flag);
				if (flag)
				{
					(allNode as NodeLotPerimeterObject).MeshRenderer.enabled = enabled;
				}
			}
		}
	}
}
