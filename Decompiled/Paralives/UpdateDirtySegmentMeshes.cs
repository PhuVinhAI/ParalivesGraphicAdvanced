using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateDirtySegmentMeshes : ParaSystemBase
{
	public override void Update()
	{
		bool flag = false;
		SegmentMeshes segmentMeshes = Settings.Get<SegmentMeshes>();
		bool hasRequests = GameLoadingManager.Instance.HasRequests;
		for (int num = SegmentManager.Instance.DirtyMeshes.Count - 1; num >= 0; num--)
		{
			SegmentObject segmentObject = SegmentManager.Instance.DirtyMeshes[num];
			if (!(segmentObject == null) && segmentObject.SegmentPoints.Count > 0)
			{
				if (segmentObject.SegmentType == SegmentTypes.Wall && (segmentObject.Cluster != -1 || PlayerManager.Instance.Players[0].SegmentInPlacement == segmentObject) && SegmentManager.Instance.ChangedWallHeightWaitFrames == 0)
				{
					flag = CreateWallSegmentMesh(segmentObject as SegmentWallObject) || flag;
					SegmentManager.Instance.DirtyMeshes.RemoveAt(num);
				}
				if (segmentObject.SegmentType == SegmentTypes.LotPerimeter)
				{
					SegmentManager.Instance.DirtyMeshes.RemoveAt(num);
					CreateLotPerimeterSegmentMesh(segmentObject as SegmentLotPerimeterObject, segmentMeshes.LotPerimeterThickness);
				}
				if (segmentObject.SegmentType == SegmentTypes.Road)
				{
					SegmentManager.Instance.DirtyMeshes.RemoveAt(num);
					CreateRoadMesh(Settings.Get<SegmentMeshes>().RoadProfile, segmentObject);
				}
			}
		}
		if (flag && !hasRequests)
		{
			Physics.SyncTransforms();
		}
		if (SegmentManager.Instance.ChangedWallHeightWaitFrames > 0)
		{
			SegmentManager.Instance.ChangedWallHeightWaitFrames--;
		}
	}

	private void CreateRoadMesh(ulong segmentMeshProfileGUID, SegmentObject segment)
	{
		if (segment.SegmentPoints.Count == 0)
		{
			return;
		}
		List<Vector3> segmentPoints = segment.SegmentPoints;
		Vector3[] array = new Vector3[segmentPoints.Count];
		Vector3 vector = segmentPoints[0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = segmentPoints[i] - vector;
		}
		bool flag = false;
		SegmentMeshCreationRequest segmentMeshCreationRequest = null;
		if (segment.MeshRequestID <= 0)
		{
			if (!(segment is SegmentWallObject))
			{
				SegmentMeshProfile segmentMeshProfileByGUID = Settings.Get<SegmentMeshes>().GetSegmentMeshProfileByGUID(segmentMeshProfileGUID);
				segmentMeshCreationRequest = SegmentMeshCreationManager.Instance.CreateRequest(segmentMeshProfileByGUID, segment.NodeA, segment.NodeB, array, null, segmentMeshProfileByGUID.Height, segmentMeshProfileByGUID.Width, segmentMeshProfileByGUID.YOffset, null, createHolesForItems: false, flag);
			}
			segment.MeshRequestID = segmentMeshCreationRequest.RequestID;
		}
		if (flag)
		{
			segmentMeshCreationRequest = SegmentMeshCreationManager.Instance.GetResults(segment.MeshRequestID);
		}
		if (segmentMeshCreationRequest != null && segment is SegmentRoadObject)
		{
			SegmentRoadObject segmentRoadObject = segment as SegmentRoadObject;
			if (segmentRoadObject.MeshFilter.mesh != null)
			{
				Object.Destroy(segmentRoadObject.MeshFilter.mesh);
			}
			if (segmentMeshCreationRequest.ResultingMeshes.Count > 0)
			{
				Mesh customMesh = segmentMeshCreationRequest.ResultingMeshes[0].CustomMesh;
				segmentRoadObject.MeshFilter.mesh = customMesh;
				segmentRoadObject.MeshRenderer.material.color = ((PlayerManager.Instance.GetHybridPlayer(0).Player.SegmentSelected == segmentRoadObject) ? HybridReferences.Instance.RoadSelectedColor : HybridReferences.Instance.RoadColor);
			}
			segment.MeshRequestID = -1;
		}
	}

	private void CreateRoadSegmentMesh(SegmentRoadObject road)
	{
		Vector3[] array = new Vector3[road.SegmentPoints.Count];
		Vector3 vector = road.SegmentPoints[0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = road.SegmentPoints[i] - vector;
		}
		float width = 4f;
		if (road.MeshFilter.mesh != null)
		{
			Object.Destroy(road.MeshFilter.mesh);
		}
		Mesh mesh = SegmentMeshCreationService.GenerateMesh(array, width);
		road.MeshFilter.mesh = mesh;
		road.MeshRenderer.material.color = ((PlayerManager.Instance.GetHybridPlayer(0).Player.SegmentSelected == road) ? HybridReferences.Instance.RoadSelectedColor : HybridReferences.Instance.RoadColor);
	}

	private void CreateLotPerimeterSegmentMesh(SegmentLotPerimeterObject lotPerimeter, float thickness)
	{
		if (lotPerimeter.SegmentPoints.Count > 0)
		{
			Vector3[] array = new Vector3[lotPerimeter.SegmentPoints.Count];
			Vector3 vector = lotPerimeter.SegmentPoints[0];
			for (int i = 0; i < array.Length; i++)
			{
				float heightAtWorldPosition = TerrainManager.Instance.GetHeightAtWorldPosition(lotPerimeter.SegmentPoints[i]);
				array[i] = lotPerimeter.SegmentPoints[i] - vector;
				array[i].y = heightAtWorldPosition;
			}
			if (lotPerimeter.MeshFilter.mesh != null)
			{
				Object.Destroy(lotPerimeter.MeshFilter.mesh);
			}
			Mesh mesh = SegmentMeshCreationService.GenerateMesh(array, thickness);
			lotPerimeter.MeshFilter.mesh = mesh;
			lotPerimeter.gameObject.GetOrAddComponent<MeshCollider>().sharedMesh = mesh;
			lotPerimeter.MeshRenderer.material.color = ((PlayerManager.Instance.GetHybridPlayer(0).Player.SegmentSelected == lotPerimeter) ? HybridReferences.Instance.LotSegmentSelectedColor : HybridReferences.Instance.LotSegmentColor);
			lotPerimeter.MeshRenderer.material.SetVector("_Tiling", new Vector2(lotPerimeter.Length, 1f));
		}
	}

	private bool CreateWallSegmentMesh(SegmentWallObject segment)
	{
		Wall wallSettings = Settings.Get<Wall>();
		int layer = segment.Layer;
		int cluster = segment.Cluster;
		List<Vector3> segmentPoints = segment.SegmentPoints;
		Vector3[] array = new Vector3[segmentPoints.Count];
		Vector3 vector = segmentPoints[0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = segmentPoints[i] - vector;
		}
		foreach (SegmentWallSectionObject wallSection in segment.WallSections)
		{
			CreateWallMeshRequest(cluster, layer, wallSection, segment, wallSettings, array);
		}
		CreateWallMeshRequest(cluster, layer, segment.OutlineSection, segment, wallSettings, array);
		if (segment.WaitingForSideCheck)
		{
			segment.WaitingForSideCheck = false;
			foreach (SegmentWallSectionObject wallSection2 in segment.WallSections)
			{
				if (!(wallSection2.SideA == null) && !(wallSection2.SideA.Mesh == null) && !(wallSection2.SideA.Mesh.normals[0] == wallSection2.SideCheckNormal))
				{
					Color[] colorsSideA = wallSection2.ColorsSideA;
					ulong surfaceSideAGUID = wallSection2.SurfaceSideAGUID;
					wallSection2.ColorsSideA = wallSection2.ColorsSideB;
					wallSection2.SurfaceSideAGUID = wallSection2.SurfaceSideBGUID;
					wallSection2.ColorsSideB = colorsSideA;
					wallSection2.SurfaceSideBGUID = surfaceSideAGUID;
				}
			}
		}
		return true;
	}

	private void CreateWallMeshRequest(int parentCluster, int parentLayer, SegmentWallSectionObject section, SegmentWallObject segment, Wall wallSettings, Vector3[] positions)
	{
		WallMeshCreationRequest wallMeshCreationRequest = null;
		int num = ((PlayerManager.Instance.Players[0].SegmentInPlacement == segment && parentCluster == -1) ? segment.PlacedAtHeight : 0);
		float num2 = (float)(WallHeightManager.Instance.GetFloorHeight(segment.LotPlacedOnGUID, parentCluster, parentLayer) + section.StartHeight + num) * wallSettings.StepHeight;
		if (section.MeshRequestID <= 0)
		{
			float wallThickness = (float)segment.Thickness * wallSettings.ThicknessUnits;
			float wallHeight = (float)(section.EndHeight - section.StartHeight) * wallSettings.StepHeight;
			List<MoldingObject> moldings = section.Moldings;
			wallMeshCreationRequest = WallMeshCreationManager.Instance.CreateRequest(section, segment.NodeA, segment.NodeB, positions, moldings, wallHeight, wallThickness, num2, createHoles: true, section.MeshRequestAsync);
			section.MeshRequestID = wallMeshCreationRequest.RequestID;
		}
		if (section.MeshRequestAsync)
		{
			wallMeshCreationRequest = WallMeshCreationManager.Instance.GetResults(section.MeshRequestID);
		}
		if (wallMeshCreationRequest == null)
		{
			return;
		}
		section.MeshRequestID = -1;
		section.transform.localPosition = new Vector3(0f, num2, 0f);
		NodeWallObject nodeWallObject = (NodeWallObject)segment.NodeA;
		NodeWallObject nodeWallObject2 = (NodeWallObject)segment.NodeB;
		if (section.IsFence)
		{
			SetMesh(null, section.Top);
			SetMesh(null, section.SideA);
			SetMesh(null, section.SideB);
			SetMesh(wallMeshCreationRequest.FenceMesh, section.Fence);
			section.NavmeshColliderSideA.MeshCollider.sharedMesh = wallMeshCreationRequest.SideAWithoutHoles;
			section.NavmeshColliderSideB.MeshCollider.sharedMesh = wallMeshCreationRequest.SideBWithoutHoles;
			Transform transform = section.Fence.transform;
			FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(section.FenceGUID);
			NodeManager.Instance.DirtyFenceNodes.AddUnique(nodeWallObject);
			NodeManager.Instance.DirtyFenceNodes.AddUnique(nodeWallObject2);
			nodeWallObject.FencePost.GetFenceMeshFilter();
			nodeWallObject2.FencePost.GetFenceMeshFilter();
			Transform transform2 = nodeWallObject.FencePost.transform;
			Transform transform3 = nodeWallObject2.FencePost.transform;
			transform2.localPosition = new Vector3(0f, section.transform.localPosition.y, 0f);
			transform3.localPosition = new Vector3(0f, section.transform.localPosition.y, 0f);
			transform.LookAt(nodeWallObject2.transform.position, Vector3.up);
			transform.localEulerAngles = new Vector3(0f, section.Fence.transform.localEulerAngles.y, 0f) - new Vector3(0f, 90f, 0f);
			(int, int) nbConnectedFencesAndWalls = nodeWallObject.GetNbConnectedFencesAndWalls();
			int item = nbConnectedFencesAndWalls.Item1;
			int item2 = nbConnectedFencesAndWalls.Item2;
			(int, int) nbConnectedFencesAndWalls2 = nodeWallObject2.GetNbConnectedFencesAndWalls();
			int item3 = nbConnectedFencesAndWalls2.Item1;
			int item4 = nbConnectedFencesAndWalls2.Item2;
			bool flag = item > 0 && (item2 == 0 || item > 1);
			bool flag2 = item3 > 0 && (item4 == 0 || item3 > 1);
			float num3 = 1f;
			if (!flag && !flag2)
			{
				num3 = 0f;
			}
			if (!flag2 && flag)
			{
				num3 = 1f;
			}
			if (flag2 && !flag)
			{
				num3 = 0f;
			}
			transform.position = transform2.position + transform.right * fenceByGUID.ExtremityPadding * num3;
			transform.localPosition = new Vector3(transform.localPosition.x, 0f, transform.localPosition.z);
		}
		else
		{
			SetMesh(wallMeshCreationRequest.TopMesh, section.Top);
			SetMesh(wallMeshCreationRequest.SideAMesh, section.SideA, wallMeshCreationRequest.SideAWithoutHoles);
			SetMesh(wallMeshCreationRequest.SideBMesh, section.SideB, wallMeshCreationRequest.SideBWithoutHoles);
			SetMesh(null, section.Fence);
			section.NavmeshColliderSideA.MeshCollider.sharedMesh = wallMeshCreationRequest.SideAWithoutHoles;
			section.NavmeshColliderSideB.MeshCollider.sharedMesh = wallMeshCreationRequest.SideBWithoutHoles;
			section.LengthOffsetNodeASideA = wallMeshCreationRequest.PointASideA.OffsetFromBasePoint;
			section.LengthOffsetNodeBSideA = wallMeshCreationRequest.PointBSideA.OffsetFromBasePoint;
			section.LengthOffsetNodeASideB = wallMeshCreationRequest.PointASideB.OffsetFromBasePoint;
			section.LengthOffsetNodeBSideB = wallMeshCreationRequest.PointBSideB.OffsetFromBasePoint;
			NodeManager.Instance.DirtyFenceNodes.AddUnique(nodeWallObject);
			NodeManager.Instance.DirtyFenceNodes.AddUnique(nodeWallObject2);
			foreach (MoldingObject molding in section.Moldings)
			{
				foreach (MoldingObjectRenderer visual in molding.Visuals)
				{
					Object.Destroy(visual.gameObject);
				}
				molding.Visuals.Clear();
			}
			foreach (WallMeshCreationManagerMoldingObject moldingPart in wallMeshCreationRequest.MoldingParts)
			{
				AddMoldingPart(moldingPart, section);
			}
			foreach (MoldingObject molding2 in section.Moldings)
			{
				List<MoldingObjectRenderer> visuals = molding2.Visuals;
				if (visuals.Count == 0)
				{
					MoldingManager.Instance.DestroyMolding(molding2);
				}
				if (visuals.Count > 1)
				{
					for (int num4 = visuals.Count - 1; num4 > 0; num4--)
					{
						MoldingManager.Instance.DestroyMoldingVisual(visuals[num4]);
						Object.Destroy(visuals[num4].gameObject);
						molding2.Visuals.RemoveAt(num4);
					}
				}
			}
		}
		SegmentManager.Instance.DirtyMaterials.AddUnique(segment);
	}

	private void AddMoldingPart(WallMeshCreationManagerMoldingObject moldingPartData, SegmentWallSectionObject section)
	{
		Moldings moldings = Settings.Get<Moldings>();
		foreach (MoldingObject molding in section.Moldings)
		{
			if (molding.Data.MoldingSettingGUID == moldingPartData.MoldingSettingGUID && molding.Data.IsOnSideA == moldingPartData.IsOnSideA)
			{
				bool num = moldingPartData.MeshGUID == 0;
				Mesh mesh = (num ? moldingPartData.CustomMesh : AssetManager.Instance.GetMesh(moldingPartData.MeshGUID));
				MoldingElement moldingByGUID = moldings.GetMoldingByGUID(molding.Data.MoldingSettingGUID);
				MoldingObjectRenderer item = (num ? MoldingManager.Instance.CreateMoldingVisualForCustomMesh(molding, mesh, moldingByGUID) : MoldingManager.Instance.CreateMoldingVisual(molding, moldingPartData.Position, Quaternion.Euler(moldingPartData.Rotation), moldingPartData.Scale, mesh, moldingByGUID));
				molding.Visuals.Add(item);
				break;
			}
		}
	}

	private void SetMesh(Mesh meshWithHoles, SegmentWallSectionRenderer renderer, Mesh meshWithoutHoles = null)
	{
		if (meshWithoutHoles == null)
		{
			meshWithoutHoles = meshWithHoles;
		}
		Object.Destroy(renderer.MeshFilter.mesh);
		Object.Destroy(renderer.MeshFilter.sharedMesh);
		Object.Destroy(renderer.MeshCollider.sharedMesh);
		Object.Destroy(renderer.MeshWithHoles);
		Object.Destroy(renderer.Mesh);
		renderer.MeshWithHoles = meshWithHoles;
		renderer.Mesh = meshWithoutHoles;
		renderer.MeshFilter.mesh = meshWithHoles;
		ItemObjectInPlacement itemInPlacement = PlayerManager.Instance.GetHybridPlayer(0).Player.ItemInPlacement;
		if (itemInPlacement != null && itemInPlacement.Item.IsWallItem)
		{
			renderer.MeshCollider.sharedMesh = meshWithoutHoles;
		}
		else
		{
			renderer.MeshCollider.sharedMesh = meshWithHoles;
		}
	}
}
