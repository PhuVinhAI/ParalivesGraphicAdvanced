using System.Collections.Generic;
using UnityEngine;

public class CreatePlatformAction : UndoRedoAction
{
	public ZoneWallPlatformObject Platform;

	public List<NodeObject> Nodes;

	public int Height;

	public ZoneWallPlatformObject OldPlatform;

	public int OldHeight;

	public int Layer;

	public int Cluster;

	public Color[] PlatformColors;

	public ulong SwatchGUID;

	public ulong SurfaceGUID;

	public float FloorOrientation;

	public bool IsCeiling;

	public override void Undo()
	{
		if (Platform == null)
		{
			ZoneWallPlatformObject newPlatformFromNodesAndHeight = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, Height);
			if (newPlatformFromNodesAndHeight == null)
			{
				return;
			}
			Platform = newPlatformFromNodesAndHeight;
		}
		Platform.gameObject.SetActive(value: false);
		Platform.UndersideRenderer.gameObject.SetActive(value: false);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Platform.WallZone);
		SwitchItemsToPlatform(OldPlatform, Platform);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	public override void Redo()
	{
		if (Platform == null)
		{
			ZoneWallObject zoneWallObject = null;
			foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
			{
				if (zonesInOwnLot.IsGlobal)
				{
					continue;
				}
				bool flag = true;
				foreach (ZoneSegment segment in zonesInOwnLot.Segments)
				{
					if (flag && !Nodes.Contains(segment.FirstNode))
					{
						flag = false;
					}
				}
				if (flag)
				{
					zoneWallObject = zonesInOwnLot as ZoneWallObject;
				}
			}
			ZoneWallPlatformObject zoneWallPlatformObject = ZoneManager.Instance.CreatePlatformAndUnderside(zoneWallObject, Height, PlatformColors, SurfaceGUID, FloorOrientation);
			zoneWallObject.Platforms.Add(zoneWallPlatformObject);
			Platform = zoneWallPlatformObject;
		}
		else
		{
			Platform.gameObject.SetActive(value: true);
			Platform.UndersideRenderer.gameObject.SetActive(value: true);
		}
		SwitchItemsToPlatform(Platform, OldPlatform);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Platform.WallZone);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	private void SwitchItemsToPlatform(ZoneWallPlatformObject to, ZoneWallPlatformObject from)
	{
		if (OldPlatform == null)
		{
			ZoneWallPlatformObject newPlatformFromNodesAndHeight = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, OldHeight);
			if (newPlatformFromNodesAndHeight != null)
			{
				OldPlatform = newPlatformFromNodesAndHeight;
				to = OldPlatform;
			}
		}
		foreach (ItemObjectRoot itemsOnThi in from.ItemsOnThis)
		{
			to.ItemsOnThis.Add(itemsOnThi);
			itemsOnThi.FloorPlacedOn = to;
		}
		from.ItemsOnThis.Clear();
	}

	public override void Cleanup()
	{
		if (Platform == null)
		{
			return;
		}
		ZoneWallObject wallZone = Platform.WallZone;
		List<ZoneWallPlatformObject> list = new List<ZoneWallPlatformObject>();
		foreach (ZoneWallPlatformObject platform in wallZone.Platforms)
		{
			if (platform != Platform)
			{
				list.Add(platform);
			}
		}
		Object.Destroy(Platform.gameObject);
		wallZone.Platforms = list;
	}
}
