using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ZoneObject : NodeSegmentZoneBaseObject
{
	public bool IsGlobal;

	public Vector3 AveragePosition;

	public float SurfaceArea;

	public List<ZoneSegment> Segments = new List<ZoneSegment>();

	public bool CeilingInvisibleBecauseOfLayers { get; set; }

	public bool CeilingInvisibleBecauseOfLotLoading { get; set; }

	public bool UndersideInvisibleBecauseOfCameraWallMode { get; set; }

	public void PrintSegments()
	{
		string text = "ZoneObject Segments: ";
		foreach (ZoneSegment segment in Segments)
		{
			string text2 = $"From {segment.FirstNode.Position}, AtoB {segment.FromAToB}, with points: ";
			text2 += string.Join(", ", segment.Segment.SegmentPoints.Select((Vector3 x) => x.ToString()).ToArray());
			text = text + text2 + "\n";
		}
		Debug.Log(text);
	}

	public virtual int GetPrice()
	{
		return 0;
	}

	public virtual Vector3 RandomPositionInZone()
	{
		ulong lotPlacedOnGUID = Segments[0].Segment.LotPlacedOnGUID;
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotPlacedOnGUID);
		ZoneSegment zoneSegment = Segments[Random.Range(0, Segments.Count)];
		Vector3 b = Vector3.Lerp(zoneSegment.Segment.NodeA.Position, zoneSegment.Segment.NodeB.Position, Random.Range(0f, 1f));
		Vector3 result = Vector3.Lerp(AveragePosition, b, Random.Range(0f, 1f));
		result.y = WallHeightManager.Instance.GetFloorWorldY(lotPlacedOnGUID, lotByGUID.Data.LayerOffset);
		return result;
	}
}
