using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class MessageUseSegmentToCreateGridEvent : ParaMessageSystem<MessageUseSegmentToCreateGrid>
{
	public override void UpdateMessage(MessageUseSegmentToCreateGrid message)
	{
		SegmentObject segmentUsed = message.SegmentUsed;
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(segmentUsed.LotPlacedOnGUID);
		if (lotByGUID != null)
		{
			Vector3 position = segmentUsed.NodeA.Position;
			Vector3 position2 = segmentUsed.NodeB.Position;
			Vector2 vector = new Vector2(position.x, position.z);
			Vector2 vector2 = new Vector2(position2.x, position2.z);
			float angleBetweenTwoVectors = MathService.GetAngleBetweenTwoVectors(vector, vector2, Vector2.zero, new Vector2(0f, 1f));
			float num = (message.UseSegmentLength ? segmentUsed.Length : Settings.Get<WallPlacementGrid>().DefaultCellDimension);
			lotByGUID.Data.SavedGridData.Rotation = 0f - angleBetweenTwoVectors;
			lotByGUID.Data.SavedGridData.CellDimension = num;
			Vector2 vector3 = vector;
			if (!message.UseSegmentLength)
			{
				float num2 = TestGrid(vector, num, 0f - angleBetweenTwoVectors, segmentUsed.LotPlacedOnGUID, segmentUsed.Cluster, segmentUsed.Layer);
				float num3 = TestGrid(vector2, num, 0f - angleBetweenTwoVectors, segmentUsed.LotPlacedOnGUID, segmentUsed.Cluster, segmentUsed.Layer);
				vector3 = ((num2 <= num3) ? vector : vector2);
			}
			lotByGUID.Data.SavedGridData.OffsetFromOrigin = vector3;
			lotByGUID.IsSaveDirty = true;
			if (!message.fromMoveLot)
			{
				UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(message.PlayerIndex);
				uIBuildModeCatalog.Show();
				uIBuildModeCatalog.SetModeFromShortcut(GameStates.PlaceSegment, SegmentTypes.Wall, Settings.Get<BuildModeCatalogTags>().WallModeTag);
			}
			GameplaySetter gameplaySetter = new GameplaySetter();
			gameplaySetter.InMod(ModManager.Instance.MyOptionsMod.GUID);
			gameplaySetter.SetUsesWallGrid(usesWallGrid: true);
		}
	}

	private float TestGrid(Vector2 originPoint, float gridSize, float gridRotation, ulong lotGUID, int cluster, int layer)
	{
		float num = 0f;
		List<NodeObject> lotNodes = NodeManager.Instance.GetLotNodes(lotGUID);
		float f = gridRotation * (float)Math.PI / 180f;
		foreach (NodeObject item in lotNodes)
		{
			if (item.Cluster == cluster && item.Layer == layer)
			{
				Vector2 vector = new Vector2(item.Position.x, item.Position.z);
				float2 zero = float2.zero;
				zero.x = Mathf.Cos(f);
				zero.y = Mathf.Sin(f);
				float2 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(originPoint, zero, vector);
				float num2 = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, originPoint) / gridSize) * gridSize;
				float f2 = (gridRotation + 90f) * (float)Math.PI / 180f;
				float2 float5 = new float2(Mathf.Cos(f2), Mathf.Sin(f2));
				float2 float6 = new float2(originPoint.x + num2 * Mathf.Cos(f), originPoint.y + num2 * Mathf.Sin(f));
				float2 float7 = new float2(originPoint.x - num2 * Mathf.Cos(f), originPoint.y - num2 * Mathf.Sin(f));
				closestPointOnInfiniteLine = ((Vector2.Distance(float6, vector) > Vector2.Distance(float7, vector)) ? float7 : float6);
				float2 closestPointOnInfiniteLine2 = MathService.GetClosestPointOnInfiniteLine(closestPointOnInfiniteLine, new float2(zero.y, 0f - zero.x), vector);
				num2 = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, closestPointOnInfiniteLine2) / gridSize) * gridSize;
				float2 float8 = new float2(closestPointOnInfiniteLine.x + num2 * float5.x, closestPointOnInfiniteLine.y + num2 * float5.y);
				float2 float9 = new float2(closestPointOnInfiniteLine.x - num2 * float5.x, closestPointOnInfiniteLine.y - num2 * float5.y);
				float2 float10 = ((Vector2.Distance(float8, vector) > Vector2.Distance(float9, vector)) ? float9 : float8);
				num += Vector2.Distance(float10, vector);
			}
		}
		return num;
	}
}
