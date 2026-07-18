using System.Collections.Generic;
using UnityEngine;

public class LotPerimeterZoneObject : ZoneObject
{
	public UITownMapLotIcon UIWidget;

	public ulong LotGUID;

	public string DisplayName = "";

	public string Description;

	public int FrontSegmentIndex;

	public Vector3 CameraPositionForThumbnail;

	public Quaternion CameraRotationForThumbnail;

	public bool IsUsingProxyPremadeLot;

	public ulong ProxyPremadeLotGUID;

	public override SegmentTypes SegmentType => SegmentTypes.LotPerimeter;

	public ulong RealLotGUID
	{
		get
		{
			if (IsUsingProxyPremadeLot)
			{
				return ProxyPremadeLotGUID;
			}
			return LotGUID;
		}
	}

	public ulong HouseholdOwnerGUID
	{
		get
		{
			foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
			{
				if ((!SavedGameManager.Instance.CurrentSavedGame.IsTown || allHousehold.Data.Characters.Count > 0) && allHousehold.Data.OwnedLots.Contains(LotGUID))
				{
					return allHousehold.GUID;
				}
			}
			return 0uL;
		}
	}

	public ulong GetLotTypeGUID()
	{
		if (LotGUID == 0L)
		{
			return 0uL;
		}
		return LotManager.Instance.GetLotByGUID(LotGUID)?.Data.LotTypeGUID ?? 0;
	}

	public override Vector3 RandomPositionInZone()
	{
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(RealLotGUID);
		ZoneSegment zoneSegment = Segments[Random.Range(0, Segments.Count)];
		Vector3 b = Vector3.Lerp(zoneSegment.Segment.NodeA.Position, zoneSegment.Segment.NodeB.Position, Random.Range(0f, 1f));
		Vector3 result = Vector3.Lerp(AveragePosition, b, Random.Range(0f, 1f));
		result.y = WallHeightManager.Instance.GetFloorWorldY(RealLotGUID, lotByGUID.Data.LayerOffset);
		return result;
	}

	public List<Vector3> GetPoints()
	{
		List<Vector3> list = new List<Vector3>();
		foreach (ZoneSegment segment in Segments)
		{
			list.Add(segment.FirstNode.Position);
		}
		list.Add(Segments[0].FirstNode.Position);
		return list;
	}
}
