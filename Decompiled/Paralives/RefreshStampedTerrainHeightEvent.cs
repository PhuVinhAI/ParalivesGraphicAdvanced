using Unity.Mathematics;
using UnityEngine;

public class RefreshStampedTerrainHeightEvent : ParaMessageSystem<MessageRefreshStampedTerrainHeight>
{
	public override void UpdateMessage(MessageRefreshStampedTerrainHeight message)
	{
		TerrainManager instance = TerrainManager.Instance;
		SegmentObject segment = message.Segment;
		Vector3 position = segment.NodeA.Position;
		_ = segment.NodeB.Position;
		Vector3 vector = position;
		float heightMapsPointSpacing = instance.Chunks.HeightMapsPointSpacing;
		int2 int5 = new int2((int)Mathf.Round(vector.x / heightMapsPointSpacing), (int)Mathf.Round(vector.z / heightMapsPointSpacing));
		instance.SetStampedHeightAtHeightMapPosition(int5.x, int5.y, vector.y, 1f);
	}
}
