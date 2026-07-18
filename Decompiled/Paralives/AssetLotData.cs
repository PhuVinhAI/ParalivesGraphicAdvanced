using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssetLotData
{
	public ulong LotTypeGUID;

	public ulong[] Companies;

	public int LayerOffset;

	public int MinimumLayer = -1;

	public Vector3 ImpostorEntrancePosition;

	public List<Vector2> ImpostorTilings = new List<Vector2>();

	public List<AssetLotDataNode> Nodes = new List<AssetLotDataNode>();

	public List<AssetLotDataWall> Walls = new List<AssetLotDataWall>();

	public List<AssetLotDataZone> Zones = new List<AssetLotDataZone>();

	public List<AssetLotDataItem> Items = new List<AssetLotDataItem>();

	public List<AssetBillData> Bills = new List<AssetBillData>();

	public List<MailboxLetterData> MailboxLetters = new List<MailboxLetterData>();

	public List<MasterStateData> MasterStates = new List<MasterStateData>();

	public AssetLotGridData SavedGridData = new AssetLotGridData();

	public float TimePurchased;

	public int CachedLotValue;

	public int CachedBedrooms = -1;

	public int CachedBathrooms = -1;

	public float CachedSurface = -1f;

	public AssetLotData GetDataForPremade()
	{
		return new AssetLotData
		{
			Nodes = Nodes.Copy(),
			Walls = Walls.Copy(),
			Zones = Zones.Copy(),
			Items = Items.Copy(),
			LayerOffset = LayerOffset,
			MinimumLayer = MinimumLayer,
			ImpostorEntrancePosition = ImpostorEntrancePosition,
			CachedSurface = CachedSurface,
			CachedLotValue = CachedLotValue,
			CachedBedrooms = CachedBedrooms,
			CachedBathrooms = CachedBathrooms,
			LotTypeGUID = LotTypeGUID,
			Companies = Companies
		};
	}
}
