using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class WallMeshCreationManager : RequestManagerBase<WallMeshCreationRequest>
{
	private MeshPart _meshPartTop = new MeshPart();

	private MeshPart _meshPartSideA = new MeshPart();

	private MeshPart _meshPartSideAWithoutHoles = new MeshPart();

	private MeshPart _meshPartSideB = new MeshPart();

	private MeshPart _meshPartSideBWithoutHoles = new MeshPart();

	private MeshPart _meshPartCombined = new MeshPart();

	public SpecialLots SpecialLotSetting;

	public static WallMeshCreationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		SpecialLotSetting = Settings.Get<SpecialLots>();
	}

	public WallMeshCreationRequest CreateRequest(SegmentWallSectionObject wallSection, NodeObject nodeA, NodeObject nodeB, Vector3[] segmentPoints, List<MoldingObject> moldings, float wallHeight, float wallThickness, float yPosition, bool createHoles, bool async = false)
	{
		WallMeshCreationRequest wallMeshCreationRequest = CreateRequest();
		wallMeshCreationRequest.WallSection = wallSection;
		wallMeshCreationRequest.NodeA = nodeA;
		wallMeshCreationRequest.NodeB = nodeB;
		wallMeshCreationRequest.SegmentPoints = segmentPoints;
		wallMeshCreationRequest.Moldings = moldings;
		wallMeshCreationRequest.WallHeight = wallHeight;
		wallMeshCreationRequest.WallThickness = wallThickness;
		wallMeshCreationRequest.WallYPosition = yPosition;
		wallMeshCreationRequest.CreateHoles = createHoles;
		wallMeshCreationRequest.Async = async;
		if (!async)
		{
			ForceRunRequest(wallMeshCreationRequest.RequestID);
		}
		return wallMeshCreationRequest;
	}

	protected override void RunRequest(WallMeshCreationRequest request)
	{
		if (!request.Async)
		{
			while (!IsCompleted(request))
			{
				UpdateRequest(request);
			}
		}
	}

	protected override void UpdateRequest(WallMeshCreationRequest request)
	{
		if (request.CurrentPhase == WallMeshCreationPhase.Started)
		{
			if (math.distance(request.SegmentPoints[0], request.SegmentPoints[request.SegmentPoints.Length - 1]) < 0.01f)
			{
				request.CurrentPhase = WallMeshCreationPhase.Ended;
				return;
			}
			UnityEngine.Object.Destroy(request.SideAMesh);
			UnityEngine.Object.Destroy(request.SideAWithoutHoles);
			UnityEngine.Object.Destroy(request.SideBMesh);
			UnityEngine.Object.Destroy(request.SideBWithoutHoles);
			UnityEngine.Object.Destroy(request.TopMesh);
			UnityEngine.Object.Destroy(request.FenceMesh);
			request.CurrentPhase = WallMeshCreationPhase.GetPoints;
			request.SegmentLength = math.distance(request.SegmentPoints[0], request.SegmentPoints[request.SegmentPoints.Length - 1]);
			request.SegmentDirectionNodeA = math.normalize(request.SegmentPoints[1] - request.SegmentPoints[0]);
			request.SegmentDirectionNodeB = math.normalize(request.SegmentPoints[request.SegmentPoints.Length - 2] - request.SegmentPoints[request.SegmentPoints.Length - 1]);
			_meshPartTop.Clear();
			_meshPartSideA.Clear();
			_meshPartSideAWithoutHoles.Clear();
			_meshPartSideB.Clear();
			_meshPartSideBWithoutHoles.Clear();
			_meshPartCombined.Clear();
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.GetPoints)
		{
			if (request.WallSection.IsFence)
			{
				FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(request.WallSection.FenceGUID);
				float num = fenceByGUID.ExtremityPadding;
				int num2 = 0;
				var (num3, num4) = (request.WallSection.Wall.NodeA as NodeWallObject).GetNbConnectedFencesAndWalls();
				if (num3 > 0 && (num4 == 0 || num3 > 1))
				{
					num2++;
				}
				var (num5, num6) = (request.WallSection.Wall.NodeB as NodeWallObject).GetNbConnectedFencesAndWalls();
				if (num5 > 0 && (num6 == 0 || num5 > 1))
				{
					num2++;
				}
				if (num * (float)num2 >= request.SegmentLength)
				{
					num = 0f;
				}
				AssetMesh meshData = AssetManager.Instance.GetAsset(fenceByGUID.MainMesh) as AssetMesh;
				Vector3 vector = new Vector3(request.SegmentLength - num * (float)num2, fenceByGUID.FenceUsesHeight ? request.WallHeight : 1f, 1f);
				bool3 axesResizable = new bool3(x: true, fenceByGUID.FenceUsesHeight, z: false);
				Vector3 pivot = new Vector3(0f, 0f - fenceByGUID.HeightOffset, 0.5f);
				Mesh mesh = MeshResizeManager.ResizeMesh(meshData, vector, axesResizable, pivot);
				if (fenceByGUID.TopMesh != 0L)
				{
					CombineInstance[] array = new CombineInstance[2]
					{
						new CombineInstance
						{
							mesh = mesh,
							transform = Matrix4x4.identity
						},
						default(CombineInstance)
					};
					AssetMesh assetMesh = AssetManager.Instance.GetAsset(fenceByGUID.TopMesh) as AssetMesh;
					mesh = MeshResizeManager.ResizeMesh(assetMesh, vector, new bool3(x: true, y: false, z: false), pivot);
					array[1] = new CombineInstance
					{
						mesh = mesh,
						transform = Matrix4x4.Translate(new Vector3(0f, request.WallHeight - assetMesh.Mesh.bounds.size.y, 0f))
					};
					Mesh mesh2 = new Mesh();
					mesh2.CombineMeshes(array);
					mesh = mesh2;
				}
				request.FenceMesh = mesh;
				request.CurrentPhase = WallMeshCreationPhase.Ended;
			}
			else
			{
				request.CurrentPhase = WallMeshCreationPhase.GetItems;
			}
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.GetItems)
		{
			request.CurrentPhase = WallMeshCreationPhase.CreateTopAndSideMeshes;
			GetItemsOnWall(request.WallSection, request.CreateHoles, request.ItemsOnWall, Settings.Get<Wall>().StepHeight);
			request.ConnectedSegments = GetConnectedSegments(request.SegmentDirectionNodeA, request.SegmentDirectionNodeB, request.NodeA, request.NodeB, request.WallSection);
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.CreateTopAndSideMeshes)
		{
			if (request.Moldings.Count > 0)
			{
				request.CurrentPhase = WallMeshCreationPhase.CreateMoldings;
			}
			else
			{
				request.CurrentPhase = WallMeshCreationPhase.Ended;
			}
			CalculateTipPoints(request);
			if (request.IsCurvedSegment)
			{
				CalculateCurvedSegmentFoldPoints(request);
				CreateCurvedSideMesh(request, forSideA: true);
				CreateCurvedSideMesh(request, forSideA: false);
				CreateCurvedTopMesh(request, forSideA: true);
				CreateCurvedTopMesh(request, forSideA: false);
			}
			else
			{
				CreateSideMeshes(request);
				CreateTopMesh(request, forSideA: true);
				CreateTopMesh(request, forSideA: false);
			}
			CreateTipMesh(request, forSideA: true);
			CreateTipMesh(request, forSideA: false);
			Mesh mesh3 = new Mesh();
			mesh3.vertices = _meshPartSideA.Vertices.ToArray();
			mesh3.triangles = _meshPartSideA.Triangles.ToArray();
			mesh3.uv = _meshPartSideA.UVs.ToArray();
			mesh3.RecalculateNormals();
			mesh3.RecalculateTangents();
			request.SideAMesh = mesh3;
			if (request.CreateHoles && !request.IsCurvedSegment)
			{
				Mesh mesh4 = new Mesh();
				mesh4.vertices = _meshPartSideAWithoutHoles.Vertices.ToArray();
				mesh4.triangles = _meshPartSideAWithoutHoles.Triangles.ToArray();
				mesh4.uv = _meshPartSideAWithoutHoles.UVs.ToArray();
				mesh4.RecalculateNormals();
				mesh4.RecalculateTangents();
				request.SideAWithoutHoles = mesh4;
			}
			else
			{
				request.SideAWithoutHoles = mesh3;
			}
			Mesh mesh5 = new Mesh();
			mesh5.vertices = _meshPartSideB.Vertices.ToArray();
			mesh5.triangles = _meshPartSideB.Triangles.ToArray();
			mesh5.uv = _meshPartSideB.UVs.ToArray();
			mesh5.RecalculateNormals();
			mesh5.RecalculateTangents();
			request.SideBMesh = mesh5;
			if (request.CreateHoles && !request.IsCurvedSegment)
			{
				Mesh mesh6 = new Mesh();
				mesh6.vertices = _meshPartSideBWithoutHoles.Vertices.ToArray();
				mesh6.triangles = _meshPartSideBWithoutHoles.Triangles.ToArray();
				mesh6.uv = _meshPartSideBWithoutHoles.UVs.ToArray();
				mesh6.RecalculateNormals();
				mesh6.RecalculateTangents();
				request.SideBWithoutHoles = mesh6;
			}
			else
			{
				request.SideBWithoutHoles = mesh5;
			}
			Mesh mesh7 = new Mesh();
			mesh7.vertices = _meshPartTop.Vertices.ToArray();
			mesh7.triangles = _meshPartTop.Triangles.ToArray();
			mesh7.uv = _meshPartTop.UVs.ToArray();
			mesh7.RecalculateNormals();
			mesh7.RecalculateTangents();
			request.TopMesh = mesh7;
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.CreateMoldings)
		{
			request.CurrentPhase = WallMeshCreationPhase.Ended;
			GenerateMoldings(request);
		}
	}

	private void GetItemsOnWall(SegmentWallSectionObject wallSection, bool createHoles, List<ItemObjectRoot> itemsOnWall, float wallStepHeight)
	{
		if (!createHoles)
		{
			return;
		}
		float num = wallSection.transform.position.y + (float)(wallSection.EndHeight - wallSection.StartHeight) * wallStepHeight;
		float y = wallSection.transform.position.y;
		if (!createHoles)
		{
			return;
		}
		foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
		{
			if (itemsOnThi != null && itemsOnThi.gameObject.activeInHierarchy && itemsOnThi.Hole != null && itemsOnThi.Hole.WallHole)
			{
				itemsOnWall.Add(itemsOnThi);
			}
		}
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		if (player.ItemInPlacement != null && player.ItemInPlacement.LastColliderType == ColliderType.Wall && player.ItemInPlacement.Item.WallSectionPlacedOn == wallSection)
		{
			itemsOnWall.Add(player.ItemInPlacement.Item);
		}
		Vector3 position = wallSection.Wall.NodeA.Position;
		Vector3 position2 = wallSection.Wall.NodeB.Position;
		Vector3 normalized = (position - position2).normalized;
		List<ItemObjectRoot> list = new List<ItemObjectRoot>(ItemManager.Instance.GetLotItems(wallSection.Wall.LotPlacedOnGUID));
		if (player.ItemInPlacement != null && player.ItemInPlacement.LastColliderType == ColliderType.Wall && player.ItemInPlacement.Item.WallSectionPlacedOn != wallSection && player.ItemInPlacement.IsNewItem)
		{
			list.Add(player.ItemInPlacement.Item);
		}
		foreach (ItemObjectRoot item in list)
		{
			if (!(item == null) && item.isActiveAndEnabled && !(item.WallSectionPlacedOn == null) && !(item.WallSectionPlacedOn == wallSection) && !(item.Hole == null) && item.Hole.WallHole)
			{
				Vector3 position3 = item.WallSectionPlacedOn.Wall.NodeA.Position;
				Vector3 position4 = item.WallSectionPlacedOn.Wall.NodeB.Position;
				float num2 = item.transform.position.y + item.CubeTransform.FinalSize.y / 2f;
				float num3 = item.transform.position.y - item.CubeTransform.FinalSize.y / 2f;
				Vector3 normalized2 = (position3 - position4).normalized;
				if (!(Mathf.Abs(normalized.x) - Mathf.Abs(normalized2.x) >= 0.001f) && !(Mathf.Abs(normalized.z) - Mathf.Abs(normalized2.z) >= 0.001f) && !(num2 < y) && !(num3 > num) && !(Vector3.Distance(position3, MathService.GetClosestPointOnInfiniteLine(position, position - position2, position3)) >= 0.001f) && !(Vector3.Distance(position4, MathService.GetClosestPointOnInfiniteLine(position2, position - position2, position4)) >= 0.001f))
				{
					itemsOnWall.Add(item);
				}
			}
		}
	}

	public List<ConnectedSegment> GetConnectedSegments(Vector3 segmentDirectionNodeA, Vector3 segmentDirectionNodeB, NodeObject nodeA, NodeObject nodeB, SegmentWallSectionObject wallSection)
	{
		float thicknessUnits = Settings.Get<Wall>().ThicknessUnits;
		ulong lotGUID = ((nodeA.LotPlacedOnGUID == 0L) ? nodeB.LotPlacedOnGUID : nodeA.LotPlacedOnGUID);
		List<ConnectedSegment> list = new List<ConnectedSegment>();
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lotGUID))
		{
			if (lotSegment == null || lotSegment.SegmentType != SegmentTypes.Wall || lotSegment.SegmentPoints.Count < 2)
			{
				continue;
			}
			bool flag = nodeA == lotSegment.NodeA;
			bool flag2 = nodeA == lotSegment.NodeB;
			bool flag3 = nodeB == lotSegment.NodeA;
			bool flag4 = nodeB == lotSegment.NodeB;
			if (!(flag ^ flag2 ^ flag3 ^ flag4))
			{
				continue;
			}
			SegmentWallObject segmentWallObject = lotSegment as SegmentWallObject;
			List<SegmentWallSectionObject> wallSections = segmentWallObject.WallSections;
			bool flag5 = false;
			foreach (SegmentWallSectionObject item2 in wallSections)
			{
				if (item2.StartHeight == wallSection.StartHeight && item2.EndHeight == wallSection.EndHeight)
				{
					flag5 = !item2.DisabledByUser && !item2.IsFence && item2.gameObject.activeInHierarchy;
				}
			}
			if (flag5)
			{
				ConnectedSegment item = new ConnectedSegment
				{
					AToA = flag,
					AToB = flag2,
					BToA = flag3,
					BToB = flag4,
					SegmentThickness = (float)segmentWallObject.Thickness * thicknessUnits
				};
				if (flag || flag3)
				{
					item.ConnectedSegmentDirection = lotSegment.SegmentPoints[1] - lotSegment.SegmentPoints[0];
				}
				else
				{
					item.ConnectedSegmentDirection = lotSegment.SegmentPoints[lotSegment.SegmentPoints.Count - 2] - lotSegment.SegmentPoints[lotSegment.SegmentPoints.Count - 1];
				}
				if (flag || flag2)
				{
					item.AngleWithConnectedSegment = Vector3.SignedAngle(segmentDirectionNodeA, item.ConnectedSegmentDirection, Vector3.up);
				}
				else
				{
					item.AngleWithConnectedSegment = Vector3.SignedAngle(segmentDirectionNodeB, item.ConnectedSegmentDirection, Vector3.up);
				}
				list.Add(item);
			}
		}
		return list;
	}

	private void CalculateTipPoints(WallMeshCreationRequest request)
	{
		Wall settings = Settings.Get<Wall>();
		request.PointASideA = GetPoint(forSideA: true, forNodeA: true);
		request.PointBSideA = GetPoint(forSideA: true, forNodeA: false);
		request.PointASideB = GetPoint(forSideA: false, forNodeA: true);
		request.PointBSideB = GetPoint(forSideA: false, forNodeA: false);
		float2 item = new float2(0f, 1f);
		request.TipABlocks.Add(item);
		request.TipBBlocks.Add(item);
		request.TopBlocks.Add(item);
		request.BottomBlocks.Add(item);
		StandardPoint GetPoint(bool forSideA, bool forNodeA)
		{
			Vector3 vector = (forNodeA ? request.SegmentPoints[0] : request.SegmentPoints[request.SegmentPoints.Length - 1]);
			Vector3 vector2 = (forNodeA ? request.SegmentDirectionNodeA : request.SegmentDirectionNodeB);
			Vector3 normalized = new Vector3(vector2.z, 0f, 0f - vector2.x).normalized;
			if ((forSideA && !forNodeA) || (!forSideA && forNodeA))
			{
				normalized *= -1f;
			}
			Vector3 vector3 = normalized * request.WallThickness * 0.5f;
			if (forSideA)
			{
				request.SideADirectionOffset = vector3;
			}
			else
			{
				request.SideBDirectionOffset = vector3;
			}
			Vector3 vector4 = vector + vector3;
			bool foundTwoSegmentsAt180Angle = false;
			float num = 0f;
			Vector3 junctionPoint = vector4;
			if (GetAdjacentConnectedSegment(out var result, out var onSameSide, forNodeA, forSideA))
			{
				Vector3 vector5 = new Vector3(result.ConnectedSegmentDirection.z, 0f, 0f - result.ConnectedSegmentDirection.x).normalized * (result.SegmentThickness * 0.5f);
				if ((forNodeA && forSideA) || (!forNodeA && !forSideA))
				{
					vector5 *= -1f;
				}
				bool found;
				float3 intersectionPointBetweenInfiniteLinesXZ = MathService.GetIntersectionPointBetweenInfiniteLinesXZ(vector4, vector4 + vector2, vector + vector5, vector + vector5 + (Vector3)result.ConnectedSegmentDirection, out found);
				if (found)
				{
					float num2 = request.WallThickness + settings.WallMeshMaxJunctionDistance;
					if (Vector3.Distance(vector4, intersectionPointBetweenInfiniteLinesXZ) < num2)
					{
						junctionPoint = intersectionPointBetweenInfiniteLinesXZ;
						num = Vector3.Distance(vector4, intersectionPointBetweenInfiniteLinesXZ);
						if (!onSameSide)
						{
							num *= -1f;
						}
					}
				}
			}
			if (foundTwoSegmentsAt180Angle)
			{
				num = 0f;
			}
			return new StandardPoint
			{
				OriginalPoint = vector4,
				JunctionPoint = junctionPoint,
				OffsetFromBasePoint = num
			};
			bool GetAdjacentConnectedSegment(out ConnectedSegment reference, out bool reference2, bool flag, bool flag2)
			{
				bool checkNegativeAngle = (flag && !flag2) || (!flag && flag2);
				bool checkSmallestAngle = true;
				ConnectedSegment closestAdjacentSegment = default(ConnectedSegment);
				bool hasAdjacentSegment = false;
				bool flag3 = true;
				FindClosestAdjacentSegment();
				if (!hasAdjacentSegment)
				{
					flag3 = false;
					checkNegativeAngle = !checkNegativeAngle;
					checkSmallestAngle = !checkSmallestAngle;
					FindClosestAdjacentSegment();
				}
				reference = closestAdjacentSegment;
				reference2 = flag3;
				return hasAdjacentSegment;
				void FindClosestAdjacentSegment()
				{
					foreach (ConnectedSegment connectedSegment in request.ConnectedSegments)
					{
						if ((!flag || connectedSegment.AToA || connectedSegment.AToB) && (flag || connectedSegment.BToA || connectedSegment.BToB))
						{
							float angleWithConnectedSegment = connectedSegment.AngleWithConnectedSegment;
							if (angleWithConnectedSegment == 0f || math.abs(angleWithConnectedSegment) >= 180f)
							{
								foundTwoSegmentsAt180Angle = true;
							}
							else if (!(angleWithConnectedSegment > 0f && checkNegativeAngle) && (!(angleWithConnectedSegment < 0f) || checkNegativeAngle))
							{
								float num3 = math.abs(angleWithConnectedSegment);
								if (!hasAdjacentSegment || (checkSmallestAngle && num3 < math.abs(closestAdjacentSegment.AngleWithConnectedSegment)) || (!checkSmallestAngle && num3 > math.abs(closestAdjacentSegment.AngleWithConnectedSegment)))
								{
									hasAdjacentSegment = true;
									closestAdjacentSegment = connectedSegment;
								}
							}
						}
					}
				}
			}
		}
	}

	private void CreateSideMeshes(WallMeshCreationRequest request)
	{
		List<Vector2> list = new List<Vector2>();
		list.Add(new float2(0f, 0f));
		list.Add(new float2(0f, 1f));
		list.Add(new float2(1f, 1f));
		list.Add(new float2(1f, 0f));
		List<List<Vector2>> list2 = new List<List<Vector2>>();
		if (request.CreateHoles)
		{
			Vector3 position = request.NodeA.Position;
			Vector3 position2 = request.NodeB.Position;
			Vector3 lhs = position2 - position;
			float num = request.SegmentLength * request.SegmentLength;
			float angleBetweenTwoVectors = MathService.GetAngleBetweenTwoVectors(new Vector2(position.x, position.z), new Vector2(position2.x, position2.z), Vector2.zero, new Vector2(0f, 1f));
			List<Vector3> list3 = new List<Vector3>();
			List<Vector2> list4 = new List<Vector2>();
			foreach (ItemObjectRoot item2 in request.ItemsOnWall)
			{
				int num2 = 0;
				HashSet<float> hashSet = new HashSet<float>();
				List<UnityEngine.Object> children = item2.GetChildren<ItemMeshReference>();
				List<(float, Vector2)> list5 = new List<(float, Vector2)>();
				if (children.Count > 0)
				{
					for (int i = 0; i < children.Count; i++)
					{
						if (list5.Count > 0)
						{
							continue;
						}
						Mesh mesh = (children[i] as ItemMeshReference).MeshFilter.mesh;
						list4.Clear();
						mesh.GetUVs(1, list4);
						if (list4.Count == 0)
						{
							continue;
						}
						list3.Clear();
						mesh.GetVertices(list3);
						float num3 = item2.transform.localEulerAngles.y - angleBetweenTwoVectors;
						if (num3 > 360f)
						{
							num3 -= 360f;
						}
						float num4 = ((num3 < 0f || num3 > 180f) ? 1f : (-1f));
						new List<float>();
						for (int j = 0; j < list4.Count; j++)
						{
							Vector2 vector = list4[j];
							if (vector.x != 0f)
							{
								hashSet.Add(vector.x);
								if (hashSet.Count > num2)
								{
									Vector2 item = new Vector2(num4 * list3[j].x, list3[j].y) * item2.CubeTransform.LocalScale.y;
									list5.Add((vector.x, item));
									num2++;
								}
							}
						}
					}
					list5.Sort(((float, Vector2) a, (float, Vector2) b) => a.Item1.CompareTo(b.Item1));
				}
				ItemCubeTransform cubeTransform = item2.CubeTransform;
				Vector3 localPosition = item2.transform.localPosition;
				if (LotManager.Instance.CurrentSpecialLot != null && LotManager.Instance.CurrentSpecialLot.GUID == request.WallSection.Wall.LotPlacedOnGUID)
				{
					localPosition.y += SpecialLotSetting.LotPosition.y;
				}
				float num5 = Mathf.Sign(item2.transform.localScale.x);
				if (list5.Count < 3)
				{
					Vector3 rhs = localPosition - position;
					float num6 = Vector3.Dot(lhs, rhs) / num;
					float num7 = MathService.InverseLerp(request.WallYPosition, request.WallYPosition + request.WallHeight, localPosition.y);
					float num8 = cubeTransform.FinalSize.x / request.SegmentLength * 0.999f * 0.5f;
					float num9 = cubeTransform.FinalSize.y / request.WallHeight * 0.5f;
					List<Vector2> list6 = new List<Vector2>();
					list6.Add(new Vector2(num6 - num8, num7 - num9));
					list6.Add(new Vector2(num6 - num8, num7 + num9));
					list6.Add(new Vector2(num6 + num8, num7 + num9));
					list6.Add(new Vector2(num6 + num8, num7 - num9));
					list2.Add(list6);
					continue;
				}
				List<Vector2> list7 = new List<Vector2>();
				foreach (var item3 in list5)
				{
					Vector3 rhs2 = localPosition - position;
					float num10 = Vector3.Dot(lhs, rhs2) / num;
					float num11 = item3.Item2.x * num5 / request.SegmentLength;
					float y = MathService.InverseLerp(request.WallYPosition, request.WallYPosition + request.WallHeight, localPosition.y + item3.Item2.y);
					list7.Add(new Vector2(num10 + num11, y));
				}
				list2.Add(list7);
			}
		}
		_ = list2.Count;
		_ = 1;
		Mesh mesh2 = null;
		Mesh mesh3 = null;
		if (list2.Count > 0)
		{
			mesh2 = MeshHoleUtils.GetSimpleQuadMesh();
			mesh3 = MeshHoleUtils.GetMeshWithHoles(list, list2);
		}
		else
		{
			mesh2 = (mesh3 = MeshHoleUtils.GetSimpleQuadMesh());
		}
		Vector3[] vertices = mesh2.vertices;
		int[] triangles = mesh2.triangles;
		Vector3[] vertices2 = mesh3.vertices;
		int[] triangles2 = mesh3.triangles;
		if (request.CreateHoles)
		{
			request.TipABlocks.Clear();
			request.TipBBlocks.Clear();
			request.TopBlocks.Clear();
			request.BottomBlocks.Clear();
			for (int num12 = 0; num12 < triangles2.Length; num12++)
			{
				int num13 = triangles2[num12];
				int num14 = ((num12 % 3 == 2) ? triangles2[num12 - 2] : triangles2[num12 + 1]);
				Vector3 vector2 = vertices2[num13];
				Vector3 vector3 = vertices2[num14];
				if ((double)vector2.x <= 0.001 && (double)vector3.x <= 0.001)
				{
					request.TipABlocks.Add(new float2(vector2.z, vector3.z));
				}
				else if (vector2.x >= 1f && vector3.x >= 1f)
				{
					request.TipBBlocks.Add(new float2(vector3.z, vector2.z));
				}
				else if (vector2.z >= 1f && vector3.z >= 1f)
				{
					request.TopBlocks.Add((vector2.x < vector3.x) ? new float2(vector2.x, vector3.x) : new float2(vector3.x, vector2.x));
				}
				else if ((double)vector2.z <= 0.001 && (double)vector3.z <= 0.001)
				{
					request.BottomBlocks.Add((vector2.x < vector3.x) ? new float2(vector2.x, vector3.x) : new float2(vector3.x, vector2.x));
				}
			}
		}
		if (request.CreateHoles)
		{
			TranslateTo3DSpace(request, vertices2, triangles2, _meshPartSideA, _meshPartSideB);
			TranslateTo3DSpace(request, vertices, triangles, _meshPartSideAWithoutHoles, _meshPartSideBWithoutHoles);
		}
		else
		{
			TranslateTo3DSpace(request, vertices, triangles, _meshPartSideA, _meshPartSideB);
		}
		UnityEngine.Object.Destroy(mesh3);
		UnityEngine.Object.Destroy(mesh2);
	}

	private void TranslateTo3DSpace(WallMeshCreationRequest request, Vector3[] normalizedVertices, int[] triangles, MeshPart meshPartSideA, MeshPart meshPartSideB)
	{
		Vector3[] mesh3DVertices = new Vector3[normalizedVertices.Length];
		Vector3[] array = new Vector3[normalizedVertices.Length];
		Vector3 vector = request.SegmentPoints[0];
		Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		float segmentLength = math.distance(vector, vector2);
		for (int i = 0; i < normalizedVertices.Length; i++)
		{
			Vector3 vector3 = normalizedVertices[i];
			float num = vector3.z * request.WallHeight;
			Vector3 vector4 = Vector3.Lerp(vector, vector2, vector3.x);
			vector4.y += num;
			mesh3DVertices[i] = vector4;
			array[i] = new Vector2(vector3.x * segmentLength, num);
		}
		int faceVerticeCount = mesh3DVertices.Length;
		List<Vector3> vertices = meshPartSideA.Vertices;
		List<Vector3> vertices2 = meshPartSideB.Vertices;
		List<Vector3> verticesCombined = _meshPartCombined.Vertices;
		Vector3[] uvs = array;
		List<Vector2> uVs = meshPartSideA.UVs;
		List<Vector2> uVs2 = meshPartSideB.UVs;
		List<Vector2> uvsCombined = _meshPartCombined.UVs;
		Vector3 normalized = new Vector3(request.SegmentDirectionNodeA.z, 0f, 0f - request.SegmentDirectionNodeA.x).normalized;
		Vector3 wallThicknessOffsetVector = normalized * request.WallThickness * 0.5f;
		Offset(vertices, uVs, request.PointASideA.OffsetFromBasePoint, request.PointBSideA.OffsetFromBasePoint, 1f);
		Offset(vertices2, uVs2, request.PointASideB.OffsetFromBasePoint, request.PointBSideB.OffsetFromBasePoint, -1f);
		int num2 = triangles.Length;
		List<int> triangles2 = meshPartSideA.Triangles;
		List<int> triangles3 = meshPartSideB.Triangles;
		List<int> triangles4 = _meshPartCombined.Triangles;
		for (int j = 0; j < num2; j++)
		{
			triangles2.Add(triangles[j]);
			triangles4.Add(triangles[j]);
		}
		for (int k = 0; k < num2; k += 3)
		{
			triangles3.Add(triangles[k + 2]);
			triangles3.Add(triangles[k + 1]);
			triangles3.Add(triangles[k]);
			triangles4.Add(triangles[k + 2] + faceVerticeCount);
			triangles4.Add(triangles[k + 1] + faceVerticeCount);
			triangles4.Add(triangles[k] + faceVerticeCount);
		}
		void Offset(List<Vector3> verticesSide, List<Vector2> uvsSide, float offsetNodeA, float offsetNodeB, float thicknessDirection)
		{
			for (int l = 0; l < faceVerticeCount; l++)
			{
				Vector3 item = mesh3DVertices[l] + thicknessDirection * wallThicknessOffsetVector;
				Vector3 vector5 = normalizedVertices[l];
				if (vector5.x <= 0f)
				{
					item += (Vector3)request.SegmentDirectionNodeA * offsetNodeA;
				}
				else if (vector5.x >= 1f)
				{
					item += (Vector3)request.SegmentDirectionNodeB * offsetNodeB;
				}
				verticesSide.Add(item);
				verticesCombined.Add(item);
				Vector3 vector6 = uvs[l];
				if (vector5.x >= 1f)
				{
					vector6.x = segmentLength + (0f - offsetNodeA) + (0f - offsetNodeB);
				}
				else if (vector5.x > 0f)
				{
					vector6.x += 0f - offsetNodeA;
				}
				uvsSide.Add(vector6);
				uvsCombined.Add(vector6);
			}
		}
	}

	private void CalculateCurvedSegmentFoldPoints(WallMeshCreationRequest request)
	{
		request.CurvedSegmentFoldPointsSideA = new List<Vector3>();
		request.CurvedSegmentFoldPointsSideB = new List<Vector3>();
		for (int i = 0; i < request.SegmentPoints.Length - 2; i++)
		{
			Vector3 vector = request.SegmentPoints[i + 1];
			float3 obj = math.normalize(request.SegmentPoints[i + 1] - request.SegmentPoints[i]);
			float3 float5 = math.normalize(request.SegmentPoints[i + 2] - request.SegmentPoints[i + 1]);
			float3 float6 = (obj + float5) * 0.5f;
			Vector3 vector2 = new Vector3(float6.z, 0f, 0f - float6.x).normalized * request.WallThickness * 0.5f;
			request.CurvedSegmentFoldPointsSideA.Add(vector + vector2);
			request.CurvedSegmentFoldPointsSideB.Add(vector - vector2);
		}
	}

	private void CreateCurvedSideMesh(WallMeshCreationRequest request, bool forSideA)
	{
		MeshPart meshPart = (forSideA ? _meshPartSideA : _meshPartSideB);
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPart.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = new Vector3(0f, request.WallHeight, 0f);
		float num = 0f;
		for (int i = 0; i < request.SegmentPoints.Length - 1; i++)
		{
			bool num2 = i == 0;
			bool flag = i == request.SegmentPoints.Length - 2;
			Vector3 vector2 = ((!num2) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i - 1] : request.CurvedSegmentFoldPointsSideB[i - 1]) : (forSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint));
			Vector3 vector3 = ((!flag) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i] : request.CurvedSegmentFoldPointsSideB[i]) : (forSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint));
			float y = 0f;
			float wallHeight = request.WallHeight;
			if (i == 0)
			{
				AddVertice(vector2);
				AddVertice(vector2 + vector);
				AddUVs(new Vector2(num, y));
				AddUVs(new Vector2(num, wallHeight));
			}
			AddVertice(vector3);
			AddVertice(vector3 + vector);
			num += Vector3.Distance(vector2, vector3);
			AddUVs(new Vector2(num, y));
			AddUVs(new Vector2(num, wallHeight));
			currentVerticeIndex = vertices.Count - 4;
			combinedCurrentVerticeIndex = combinedMeshPartVertices.Count - 4;
			if (forSideA)
			{
				AddTriangle(0);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(2);
				AddTriangle(1);
				AddTriangle(3);
			}
			else
			{
				AddTriangle(0);
				AddTriangle(2);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(3);
				AddTriangle(1);
			}
		}
		void AddTriangle(int verticeIndex)
		{
			triangles.Add(verticeIndex + currentVerticeIndex);
			combinedMeshPartTriangles.Add(verticeIndex + combinedCurrentVerticeIndex);
		}
		void AddUVs(Vector2 uv)
		{
			uvs.Add(uv);
			combinedMeshPartUVs.Add(uv);
		}
		void AddVertice(Vector3 vertice)
		{
			vertices.Add(vertice);
			combinedMeshPartVertices.Add(vertice);
		}
	}

	private void CreateTipMesh(WallMeshCreationRequest request, bool forSideA)
	{
		MeshPart meshPart = (forSideA ? _meshPartSideA : _meshPartSideB);
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPart.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		CreateTipMeshAtNode(forNodeA: true);
		CreateTipMeshAtNode(forNodeA: false);
		void AddTriangle(int verticeIndex)
		{
			triangles.Add(verticeIndex + currentVerticeIndex);
			combinedMeshPartTriangles.Add(verticeIndex + combinedCurrentVerticeIndex);
		}
		void AddUVs(Vector2 uv)
		{
			uvs.Add(uv);
			combinedMeshPartUVs.Add(uv);
		}
		void AddVertice(Vector3 vertice)
		{
			vertices.Add(vertice);
			combinedMeshPartVertices.Add(vertice);
		}
		void CreateTipMeshAtNode(bool forNodeA)
		{
			Vector3 vector = (forNodeA ? request.SegmentPoints[0] : request.SegmentPoints[request.SegmentPoints.Length - 1]);
			Vector3 zero = Vector3.zero;
			zero = ((!forSideA) ? (forNodeA ? request.PointASideB.JunctionPoint : request.PointBSideB.JunctionPoint) : (forNodeA ? request.PointASideA.JunctionPoint : request.PointBSideA.JunctionPoint));
			Vector3 vector2 = (forSideA ? vector : zero);
			Vector3 vector3 = (forSideA ? zero : vector);
			float x = Vector3.Distance(vector2, vector3);
			foreach (float2 item in forNodeA ? request.TipABlocks : request.TipBBlocks)
			{
				float y = item.x * request.WallHeight;
				float y2 = item.y * request.WallHeight;
				currentVerticeIndex = vertices.Count;
				combinedCurrentVerticeIndex = combinedMeshPartVertices.Count;
				AddVertice(vector2 + new Vector3(0f, y));
				AddVertice(vector3 + new Vector3(0f, y));
				AddVertice(vector2 + new Vector3(0f, y2));
				AddVertice(vector3 + new Vector3(0f, y2));
				AddUVs(new Vector2(0f, y));
				AddUVs(new Vector2(x, y));
				AddUVs(new Vector2(0f, y2));
				AddUVs(new Vector2(x, y2));
				if (forNodeA)
				{
					AddTriangle(0);
					AddTriangle(2);
					AddTriangle(1);
					AddTriangle(2);
					AddTriangle(3);
					AddTriangle(1);
				}
				else
				{
					AddTriangle(0);
					AddTriangle(1);
					AddTriangle(2);
					AddTriangle(2);
					AddTriangle(1);
					AddTriangle(3);
				}
			}
		}
	}

	private void CreateTopMesh(WallMeshCreationRequest request, bool forSideA)
	{
		MeshPart meshPartTop = _meshPartTop;
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPartTop.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPartTop.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPartTop.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = request.SegmentPoints[0];
		Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		Vector3 vector3 = new Vector3(0f, request.WallHeight, 0f);
		Vector3 vector4 = (forSideA ? request.SideADirectionOffset : request.SideBDirectionOffset);
		foreach (float2 topBlock in request.TopBlocks)
		{
			float x = topBlock.x;
			float y = topBlock.y;
			bool num = x <= 0f;
			bool flag = y >= 1f;
			Vector3 vector5 = Vector3.Lerp(vector, vector2, x);
			Vector3 vector6 = Vector3.Lerp(vector, vector2, y);
			Vector3 vector7 = (num ? vector : vector5);
			Vector3 vector8 = (flag ? vector2 : vector6);
			Vector3 vector9 = ((!num) ? (vector5 + vector4) : (forSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint));
			Vector3 vector10 = ((!flag) ? (vector6 + vector4) : (forSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint));
			currentVerticeIndex = vertices.Count;
			combinedCurrentVerticeIndex = combinedMeshPartVertices.Count;
			AddVertice(vector7 + vector3);
			AddVertice(vector8 + vector3);
			AddVertice(vector9 + vector3);
			AddVertice(vector10 + vector3);
			AddUVs(new Vector2(vector7.x, vector7.z));
			AddUVs(new Vector2(vector8.x, vector8.z));
			AddUVs(new Vector2(vector9.x, vector9.z));
			AddUVs(new Vector2(vector10.x, vector10.z));
			if (forSideA)
			{
				AddTriangle(0);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(3);
				AddTriangle(2);
				AddTriangle(1);
			}
			else
			{
				AddTriangle(0);
				AddTriangle(2);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(3);
				AddTriangle(1);
			}
		}
		void AddTriangle(int verticeIndex)
		{
			triangles.Add(verticeIndex + currentVerticeIndex);
			combinedMeshPartTriangles.Add(verticeIndex + combinedCurrentVerticeIndex);
		}
		void AddUVs(Vector2 uv)
		{
			uvs.Add(uv);
			combinedMeshPartUVs.Add(uv);
		}
		void AddVertice(Vector3 vertice)
		{
			vertices.Add(vertice);
			combinedMeshPartVertices.Add(vertice);
		}
	}

	private void CreateCurvedTopMesh(WallMeshCreationRequest request, bool forSideA)
	{
		MeshPart meshPartTop = _meshPartTop;
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPartTop.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPartTop.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPartTop.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = request.SegmentPoints[0];
		Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		Vector3 vector3 = new Vector3(0f, request.WallHeight, 0f);
		for (int i = 0; i < request.SegmentPoints.Length - 1; i++)
		{
			bool num = i == 0;
			bool flag = i == request.SegmentPoints.Length - 2;
			Vector3 vector4 = request.SegmentPoints[i];
			Vector3 vector5 = request.SegmentPoints[i + 1];
			Vector3 vector6 = (num ? vector : vector4);
			Vector3 vector7 = (flag ? vector2 : vector5);
			Vector3 vector8 = ((!num) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i - 1] : request.CurvedSegmentFoldPointsSideB[i - 1]) : (forSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint));
			Vector3 vector9 = ((!flag) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i] : request.CurvedSegmentFoldPointsSideB[i]) : (forSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint));
			currentVerticeIndex = vertices.Count;
			combinedCurrentVerticeIndex = combinedMeshPartVertices.Count;
			AddVertice(vector6 + vector3);
			AddVertice(vector7 + vector3);
			AddVertice(vector8 + vector3);
			AddVertice(vector9 + vector3);
			AddUVs(new Vector2(vector6.x, vector6.z));
			AddUVs(new Vector2(vector7.x, vector7.z));
			AddUVs(new Vector2(vector8.x, vector8.z));
			AddUVs(new Vector2(vector9.x, vector9.z));
			if (forSideA)
			{
				AddTriangle(0);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(3);
				AddTriangle(2);
				AddTriangle(1);
			}
			else
			{
				AddTriangle(0);
				AddTriangle(2);
				AddTriangle(1);
				AddTriangle(2);
				AddTriangle(3);
				AddTriangle(1);
			}
		}
		void AddTriangle(int verticeIndex)
		{
			triangles.Add(verticeIndex + currentVerticeIndex);
			combinedMeshPartTriangles.Add(verticeIndex + combinedCurrentVerticeIndex);
		}
		void AddUVs(Vector2 uv)
		{
			uvs.Add(uv);
			combinedMeshPartUVs.Add(uv);
		}
		void AddVertice(Vector3 vertice)
		{
			vertices.Add(vertice);
			combinedMeshPartVertices.Add(vertice);
		}
	}

	private (float3, float3) GetPositionAndDirectionAtDistance(WallMeshCreationRequest request, float curveDistance)
	{
		_ = float3.zero;
		float3 zero = float3.zero;
		Vector3[] curvePoints = request.SegmentPoints;
		float num = math.distance(curvePoints[0], curvePoints[1]);
		int num2 = Mathf.FloorToInt(curveDistance / num);
		int num3 = Mathf.CeilToInt(curveDistance / num);
		if (curveDistance <= 0f)
		{
			num2 = 0;
			num3 = 1;
		}
		else if (curveDistance >= 1f)
		{
			num2 = curvePoints.Length - 2;
			num3 = curvePoints.Length - 1;
		}
		Vector3 a = curvePoints[num2];
		Vector3 b = ((num3 < curvePoints.Length) ? curvePoints[num3] : curvePoints[num2]);
		float t = (curveDistance - num * (float)num2) / num;
		if (curveDistance >= request.SegmentLength)
		{
			t = 1f;
		}
		float3 item = Vector3.Lerp(a, b, t);
		zero = Vector3.Lerp(GetDirectionAtNodeIndex(num2), GetDirectionAtNodeIndex(num3), t);
		return (item, zero);
		Vector3 GetDirectionAtNodeIndex(int nodeIndex)
		{
			int num4 = nodeIndex + 1;
			if (nodeIndex >= curvePoints.Length - 1)
			{
				return math.normalize(curvePoints[curvePoints.Length - 1] - curvePoints[curvePoints.Length - 2]);
			}
			if (nodeIndex <= 0 || num4 <= 0)
			{
				return math.normalize(curvePoints[1] - curvePoints[0]);
			}
			return math.normalize(curvePoints[num4] - curvePoints[nodeIndex]);
		}
	}

	private void GenerateMoldings(WallMeshCreationRequest request)
	{
		Color clearColor = Color.clear;
		Moldings moldings = Settings.Get<Moldings>();
		bool isOnSideA;
		int moldingMeshVerticesCount;
		Vector3[] meshVertices;
		int[] meshTriangles;
		Vector2[] meshUVs;
		Color[] meshColors;
		Vector3[] verticeArray;
		int[] triangleArray;
		Vector2[] uvArray;
		Color[] vertexColorsArray;
		int numberOfMeshCopiesCreated;
		foreach (MoldingObject molding in request.Moldings)
		{
			MoldingElement moldingElement = moldings.GetMoldingByGUID(molding.Data.MoldingSettingGUID);
			if (moldingElement == null)
			{
				continue;
			}
			isOnSideA = molding.Data.IsOnSideA;
			List<(float3 position, float3 positionAtCenterOfSegment, float3 directionOfInsidePointToOutsidePoint, float3 normalDirectionWithoutConsideringJunctions, float segmentRatio)> normalPoints = new List<(float3, float3, float3, float3, float)>();
			List<float2> blocks = ((moldingElement.WallHeightPivot > 0.5f) ? request.TopBlocks : request.BottomBlocks);
			bool isCurvedSegment = request.SegmentPoints.Length > 2;
			if (request.SegmentPoints.Length == 2)
			{
				foreach (float2 item6 in blocks)
				{
					float x = item6.x;
					GetNormalPointAtSegmentRatio(x);
					float y = item6.y;
					GetNormalPointAtSegmentRatio(y);
				}
			}
			else if (isCurvedSegment)
			{
				Vector3 vector = request.SegmentPoints[0];
				Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
				Vector3 vector3 = new Vector3(0f, request.WallHeight * moldingElement.WallHeightPivot, 0f);
				for (int i = 0; i < request.SegmentPoints.Length; i++)
				{
					bool num = i == 0;
					bool flag = i == request.SegmentPoints.Length - 1;
					Vector3 vector4 = (flag ? (request.SegmentPoints[i] - request.SegmentPoints[i - 1]) : (request.SegmentPoints[i + 1] - request.SegmentPoints[i]));
					float3 item = Quaternion.AngleAxis(isOnSideA ? 90f : (-90f), Vector3.up) * vector4;
					Vector3 vector5 = (num ? vector : (flag ? vector2 : request.SegmentPoints[i]));
					Vector3 obj = (num ? (isOnSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint) : (flag ? (isOnSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint) : (isOnSideA ? request.CurvedSegmentFoldPointsSideA[i - 1] : request.CurvedSegmentFoldPointsSideB[i - 1])));
					Vector3 vector6 = obj + vector3;
					Vector3 vector7 = vector5 + vector3;
					Vector3 vector8 = obj - vector5;
					float item2 = Mathf.InverseLerp(0f, request.SegmentPoints.Length - 1, i);
					normalPoints.Add((vector6, vector7, vector8, item, item2));
				}
			}
			Mesh mesh = new Mesh();
			moldingMeshVerticesCount = 0;
			List<Vector3> list = new List<Vector3>();
			List<Vector2> list2 = new List<Vector2>();
			List<int> list3 = new List<int>();
			List<Color> list4 = new List<Color>();
			MoldingMesh[] meshes = moldingElement.Meshes;
			foreach (MoldingMesh moldingMesh in meshes)
			{
				ulong meshGUID = moldingMesh.MeshGUID;
				Mesh mesh2 = AssetManager.Instance.GetMesh(meshGUID);
				if (mesh2 == null)
				{
					continue;
				}
				meshVertices = mesh2.vertices;
				meshTriangles = mesh2.triangles;
				meshUVs = mesh2.uv;
				meshColors = mesh2.colors;
				List<Vector3> list5 = new List<Vector3>();
				List<Vector2> list6 = new List<Vector2>();
				List<int> list7 = new List<int>();
				List<Color> list8 = new List<Color>();
				float spacing;
				float padding;
				bool TravelAlongExteriorOfWallSegment;
				float meshHalfWidth;
				if (moldingMesh.PlacementStrategy == MoldingPlacementStrategy.Stretch)
				{
					float num2 = mesh2.bounds.extents.z * 2f;
					float num3 = mesh2.bounds.extents.x * 2f;
					List<Vector3> list9 = new List<Vector3>();
					Vector3[] array = meshVertices;
					for (int k = 0; k < array.Length; k++)
					{
						Vector3 vector9 = array[k];
						list9.Add(new Vector3(Mathf.InverseLerp(mesh2.bounds.center.x - mesh2.bounds.extents.x, mesh2.bounds.center.x + mesh2.bounds.extents.x, vector9.x), Mathf.InverseLerp(mesh2.bounds.center.y - mesh2.bounds.extents.y, mesh2.bounds.center.y + mesh2.bounds.extents.y, vector9.y), Mathf.InverseLerp(mesh2.bounds.center.z - mesh2.bounds.extents.z, mesh2.bounds.center.z + mesh2.bounds.extents.z, vector9.z)));
					}
					int num4 = 0;
					float num5 = 0f;
					for (int l = 0; l <= normalPoints.Count - 2; l++)
					{
						if (blocks.Count > 1 && l % 2 == 1)
						{
							continue;
						}
						(float3, float3, float3, float3, float) tuple = normalPoints[l];
						(float3, float3, float3, float3, float) tuple2 = normalPoints[l + 1];
						float num6 = Vector3.Angle(tuple.Item3, tuple.Item4);
						float num7 = 1f / Mathf.Cos((float)Math.PI / 180f * num6) / 1f;
						float num8 = Vector3.Angle(tuple2.Item3, tuple2.Item4);
						float num9 = 1f / Mathf.Cos((float)Math.PI / 180f * num8) / 1f;
						float3 item3 = tuple.Item1;
						float3 float5 = tuple.Item1 + (float3)((Vector3)tuple.Item3).normalized * num2 * num7;
						float3 item4 = tuple2.Item1;
						float3 float6 = tuple2.Item1 + (float3)((Vector3)tuple2.Item3).normalized * num2 * num9;
						float num10 = 0f;
						float num11 = 0f;
						if (tuple.Item5 == 0f)
						{
							bool flag2 = (isOnSideA ? request.PointASideA.OffsetFromBasePoint : request.PointASideB.OffsetFromBasePoint) >= 0f;
							num10 = Mathf.Tan((float)Math.PI / 180f * num6) * num2 * (flag2 ? (-1f) : 1f);
						}
						if (tuple2.Item5 == 1f)
						{
							bool flag3 = (isOnSideA ? request.PointBSideA.OffsetFromBasePoint : request.PointBSideB.OffsetFromBasePoint) >= 0f;
							num11 = Mathf.Tan((float)Math.PI / 180f * num8) * num2 * (flag3 ? (-1f) : 1f);
						}
						float num12 = Vector3.Distance(item3, item4);
						float num13 = num12 + ((tuple2.Item5 == 1f) ? num11 : 0f);
						float num14 = 0f;
						if (tuple.Item5 == 0f)
						{
							num14 = 0f - num10;
						}
						int num15 = 0;
						for (int m = 0; m < meshVertices.Length; m++)
						{
							Vector3 vector10 = meshVertices[m];
							Vector3 vector11 = list9[num15++];
							Vector3 vector12 = Vector3.Lerp(item3, float5, vector11.z);
							Vector3 vector13 = Vector3.Lerp(item4, float6, vector11.z);
							Vector3 vector14 = (isOnSideA ? Vector3.Lerp(vector13, vector12, vector11.x) : Vector3.Lerp(vector12, vector13, vector11.x));
							list5.Add(new Vector3
							{
								x = vector14.x,
								y = vector10.y + Mathf.Lerp(item3.y, item4.y, vector11.y),
								z = vector14.z
							});
							if (moldingMesh.AdaptUVTiling)
							{
								Vector2 vector15 = meshUVs[m];
								float t = (isOnSideA ? (1f - vector11.x) : vector11.x);
								float a = Mathf.Lerp(num5, num5 + num12, t);
								float b = Mathf.Lerp(num14 + num5, num5 + num13, t);
								float x2 = Mathf.Lerp(a, b, vector11.z) * (1f / num3) * moldingMesh.TilingX;
								list6.Add(new Vector2(x2, vector15.y));
							}
							else
							{
								list6.Add(meshUVs[m]);
							}
							if (meshColors.Length != 0)
							{
								list8.Add(meshColors[m]);
							}
							else
							{
								list8.Add(Color.clear);
							}
						}
						if (isCurvedSegment)
						{
							num5 += num12;
						}
						int[] array2 = meshTriangles;
						foreach (int num16 in array2)
						{
							list7.Add(num16 + num4 * meshVertices.Length + list.Count);
						}
						num4++;
					}
					list.AddRange(list5);
					moldingMeshVerticesCount = list.Count;
					list2.AddRange(list6);
					list3.AddRange(list7);
					list4.AddRange(list8);
				}
				else if (moldingMesh.PlacementStrategy == MoldingPlacementStrategy.Repeat)
				{
					spacing = Mathf.Max(0f, moldingMesh.Spacing);
					padding = Mathf.Max(0f, moldingMesh.Padding);
					TravelAlongExteriorOfWallSegment = true;
					meshHalfWidth = mesh2.bounds.extents.x;
					verticeArray = new Vector3[0];
					triangleArray = new int[0];
					uvArray = new Vector2[0];
					vertexColorsArray = new Color[0];
					numberOfMeshCopiesCreated = 0;
					int num17 = GoThroughSegmentAndSpawn(doSpawn: false);
					verticeArray = new Vector3[num17 * meshVertices.Length];
					triangleArray = new int[num17 * meshTriangles.Length];
					uvArray = new Vector2[num17 * meshUVs.Length];
					vertexColorsArray = new Color[num17 * meshVertices.Length];
					GoThroughSegmentAndSpawn(doSpawn: true);
					list.AddRange(verticeArray);
					moldingMeshVerticesCount = list.Count;
					list2.AddRange(uvArray);
					list3.AddRange(triangleArray);
					list4.AddRange(vertexColorsArray);
				}
				int GoThroughSegmentAndSpawn(bool doSpawn)
				{
					float num18 = meshHalfWidth + padding;
					int num19 = 0;
					for (int n = 0; n <= normalPoints.Count - 2; n++)
					{
						if (isCurvedSegment || blocks.Count <= 1 || n % 2 != 1)
						{
							bool flag4 = n == normalPoints.Count - 2;
							(float3, float3, float3, float3, float) tuple3 = normalPoints[n];
							(float3, float3, float3, float3, float) tuple4 = normalPoints[n + 1];
							float3 normal = tuple4.Item1 - tuple3.Item1;
							float3 float7 = (TravelAlongExteriorOfWallSegment ? tuple3.Item1 : tuple3.Item2);
							float3 float8 = (TravelAlongExteriorOfWallSegment ? tuple4.Item1 : tuple4.Item2);
							float num20 = Mathf.Max(0f, Vector3.Magnitude(float8 - float7) - ((!isCurvedSegment || flag4) ? padding : 0f));
							Vector3 normalized = ((Vector3)float8 - (Vector3)float7).normalized;
							float3 float9 = float7;
							float num21 = 0f;
							if (num18 < num20 && meshHalfWidth > 0f)
							{
								while (num21 + num18 < num20)
								{
									float3 float10 = float9 + (float3)normalized * num18;
									if (doSpawn)
									{
										SpawnMeshCopyAtPosition(float10, normal);
									}
									num21 += num18;
									num18 = spacing + meshHalfWidth * 2f;
									float9 = float10;
									num19++;
								}
								float num22 = num20 - num21;
								num18 -= num22;
								if (!isCurvedSegment)
								{
									num18 += padding;
								}
							}
							else
							{
								num18 -= num20;
							}
						}
					}
					return num19;
				}
			}
			mesh.vertices = list.ToArray();
			mesh.uv = list2.ToArray();
			mesh.triangles = list3.ToArray();
			mesh.colors = list4.ToArray();
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			WallMeshCreationManagerMoldingObject wallMeshCreationManagerMoldingObject = new WallMeshCreationManagerMoldingObject();
			wallMeshCreationManagerMoldingObject.MoldingSettingGUID = moldingElement.GUID;
			wallMeshCreationManagerMoldingObject.IsOnSideA = isOnSideA;
			wallMeshCreationManagerMoldingObject.CustomMesh = mesh;
			request.MoldingParts.Add(wallMeshCreationManagerMoldingObject);
			void GetNormalPointAtSegmentRatio(float segmentRatio)
			{
				(float3, float3) positionAndDirectionAtDistance = GetPositionAndDirectionAtDistance(request, segmentRatio * request.SegmentLength);
				float3 float7 = positionAndDirectionAtDistance.Item1;
				float3 item5 = positionAndDirectionAtDistance.Item2;
				float3 float8 = Quaternion.AngleAxis(isOnSideA ? 90f : (-90f), Vector3.up) * item5;
				float3 float9 = float8;
				float3 zero = float3.zero;
				if (segmentRatio == 0f)
				{
					float7 = (isOnSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint);
					zero = (isOnSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint);
					float9 = zero - (float3)request.SegmentPoints[0];
				}
				else if (segmentRatio == 1f)
				{
					float7 = (isOnSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint);
					zero = (isOnSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint);
					float9 = zero - (float3)request.SegmentPoints[1];
				}
				else
				{
					zero = float7;
					float7 += float8 * request.WallThickness * 0.5f;
					float9 = ((Vector3)float8).normalized * request.WallThickness * 0.5f;
				}
				float3 float10 = new float3(0f, request.WallHeight, 0f) * moldingElement.WallHeightPivot;
				float7 += float10;
				zero += float10;
				normalPoints.Add((float7, zero, float9, float8, segmentRatio));
			}
		}
		void SpawnMeshCopyAtPosition(Vector3 position, float3 normal)
		{
			float y2 = Vector3.SignedAngle(Vector3.forward, normal, Vector3.up) + (isOnSideA ? 90f : (-90f));
			Quaternion quaternion2 = Quaternion.Euler(0f, y2, 0f);
			for (int n = 0; n < meshVertices.Length; n++)
			{
				Vector3 vector16 = quaternion2 * meshVertices[n];
				verticeArray[n + numberOfMeshCopiesCreated * meshVertices.Length].x = position.x + vector16.x;
				verticeArray[n + numberOfMeshCopiesCreated * meshVertices.Length].y = position.y + vector16.y;
				verticeArray[n + numberOfMeshCopiesCreated * meshVertices.Length].z = position.z + vector16.z;
			}
			for (int num18 = 0; num18 < meshUVs.Length; num18++)
			{
				uvArray[num18 + numberOfMeshCopiesCreated * meshUVs.Length] = meshUVs[num18];
			}
			for (int num19 = 0; num19 < meshTriangles.Length; num19++)
			{
				triangleArray[num19 + numberOfMeshCopiesCreated * meshTriangles.Length] = meshTriangles[num19] + numberOfMeshCopiesCreated * meshVertices.Length + moldingMeshVerticesCount;
			}
			for (int num20 = 0; num20 < vertexColorsArray.Length; num20++)
			{
				if (meshColors.Length > num20)
				{
					vertexColorsArray[num20 + numberOfMeshCopiesCreated * meshColors.Length] = meshColors[num20];
				}
				else
				{
					vertexColorsArray[num20 + numberOfMeshCopiesCreated * meshColors.Length] = clearColor;
				}
			}
			numberOfMeshCopiesCreated++;
		}
	}

	protected override bool IsCompleted(WallMeshCreationRequest request)
	{
		return request.CurrentPhase == WallMeshCreationPhase.Ended;
	}
}
