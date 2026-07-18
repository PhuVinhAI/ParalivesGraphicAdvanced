using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class SegmentMeshCreationManager : RequestManagerBase<SegmentMeshCreationRequest>
{
	private MeshPart _meshPartCombined = new MeshPart();

	public static SegmentMeshCreationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public SegmentMeshCreationRequest CreateRequest(SegmentMeshProfile segmentMeshProfile, NodeObject nodeA, NodeObject nodeB, Vector3[] segmentPoints, List<MoldingObject> moldings, float inputHeight, float inputWidth, float inputYOffset, List<ItemObjectRoot> itemsOnSegment, bool createHolesForItems, bool async = false)
	{
		SegmentMeshCreationRequest segmentMeshCreationRequest = CreateRequest();
		segmentMeshCreationRequest.SegmentMeshProfile = segmentMeshProfile;
		segmentMeshCreationRequest.NodeA = nodeA;
		segmentMeshCreationRequest.NodeB = nodeB;
		segmentMeshCreationRequest.SegmentPoints = segmentPoints;
		segmentMeshCreationRequest.Moldings = moldings;
		segmentMeshCreationRequest.InputHeight = inputHeight;
		segmentMeshCreationRequest.InputWidth = inputWidth;
		segmentMeshCreationRequest.InputYOffset = inputYOffset;
		if (itemsOnSegment != null)
		{
			segmentMeshCreationRequest.ItemsOnSegment = new List<ItemObjectRoot>();
			segmentMeshCreationRequest.ItemsOnSegment.AddRange(itemsOnSegment);
		}
		segmentMeshCreationRequest.CreateHolesForItems = createHolesForItems;
		segmentMeshCreationRequest.Async = async;
		if (!async)
		{
			ForceRunRequest(segmentMeshCreationRequest.RequestID);
		}
		return segmentMeshCreationRequest;
	}

	protected override void RunRequest(SegmentMeshCreationRequest request)
	{
		if (!request.Async)
		{
			while (!IsCompleted(request))
			{
				UpdateRequest(request);
			}
		}
	}

	protected override void UpdateRequest(SegmentMeshCreationRequest request)
	{
		if (request.CurrentPhase == WallMeshCreationPhase.Started)
		{
			if (math.distance(request.SegmentPoints[0], request.SegmentPoints[request.SegmentPoints.Length - 1]) < 0.01f)
			{
				request.CurrentPhase = WallMeshCreationPhase.Ended;
				return;
			}
			request.CurrentPhase = WallMeshCreationPhase.GetPoints;
			request.SegmentLength = math.distance(request.SegmentPoints[0], request.SegmentPoints[request.SegmentPoints.Length - 1]);
			request.SegmentDirectionNodeA = math.normalize(request.SegmentPoints[1] - request.SegmentPoints[0]);
			request.SegmentDirectionNodeB = math.normalize(request.SegmentPoints[request.SegmentPoints.Length - 2] - request.SegmentPoints[request.SegmentPoints.Length - 1]);
			_meshPartCombined.Clear();
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.GetPoints)
		{
			request.CurrentPhase = WallMeshCreationPhase.GetItems;
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.GetItems)
		{
			request.CurrentPhase = WallMeshCreationPhase.CreateTopAndSideMeshes;
			FilterItemsOnSegment(request);
			request.ConnectedSegments = GetConnectedSegments(request, request.SegmentDirectionNodeA, request.SegmentDirectionNodeB, request.NodeA, request.NodeB);
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.CreateTopAndSideMeshes)
		{
			request.CurrentPhase = WallMeshCreationPhase.CreateMoldings;
			CalculateTipPoints(request);
			CalculateCurvedSegmentFoldPoints(request);
			Dictionary<ulong, MeshPart> dictionary = new Dictionary<ulong, MeshPart>();
			SegmentMesh[] meshes = request.SegmentMeshProfile.Meshes;
			foreach (SegmentMesh segmentMesh in meshes)
			{
				MeshPart meshPart = new MeshPart();
				dictionary[segmentMesh.GUID] = meshPart;
				if (segmentMesh.SegmentMeshType == SegmentMeshType.FlatSurfaceWithJoint)
				{
					FlatSurfaceWithJoint flatSurfaceWithJoint = segmentMesh.FlatSurfaceWithJoint;
					if (request.IsCurvedSegment)
					{
						CreateCurvedTopMesh(request, flatSurfaceWithJoint, meshPart, forSideA: true);
						CreateCurvedTopMesh(request, flatSurfaceWithJoint, meshPart, forSideA: false);
					}
					else
					{
						CreateTopMesh(request, flatSurfaceWithJoint, meshPart, forSideA: true);
						CreateTopMesh(request, flatSurfaceWithJoint, meshPart, forSideA: false);
					}
				}
				else if (segmentMesh.SegmentMeshType == SegmentMeshType.WallMesh)
				{
					bool forSideA = (meshPart.IsOnSideA = segmentMesh.WallMesh.IsOnSideA);
					if (request.IsCurvedSegment)
					{
						CreateCurvedSideMesh(request, meshPart, forSideA);
					}
					else
					{
						CreateSideMeshes(request, meshPart, forSideA);
					}
					CreateTipMesh(request, meshPart, forSideA);
				}
				else if (segmentMesh.SegmentMeshType == SegmentMeshType.ExtrudedShape)
				{
					ExtrudedShape extrudedShape = segmentMesh.ExtrudedShape;
					meshPart.IsOnSideA = extrudedShape.IsOnSideA;
					CreateExtrudedShapeMesh(request, segmentMesh, meshPart, extrudedShape);
				}
				else
				{
					_ = segmentMesh.SegmentMeshType;
					_ = 3;
				}
			}
			meshes = request.SegmentMeshProfile.Meshes;
			foreach (SegmentMesh segmentMesh2 in meshes)
			{
				MeshPart meshPart2 = dictionary[segmentMesh2.GUID];
				Mesh mesh = new Mesh();
				mesh.vertices = meshPart2.Vertices.ToArray();
				mesh.triangles = meshPart2.Triangles.ToArray();
				mesh.uv = meshPart2.UVs.ToArray();
				mesh.RecalculateNormals();
				request.ResultingMeshes.Add(new SegmentMeshRequestResult
				{
					SegmentMeshGUID = segmentMesh2.GUID,
					CustomMesh = mesh,
					IsOnSideA = meshPart2.IsOnSideA
				});
			}
		}
		else if (request.CurrentPhase == WallMeshCreationPhase.CreateMoldings)
		{
			request.CurrentPhase = WallMeshCreationPhase.MergeMeshes;
			if (request.Moldings != null && request.Moldings.Count > 0)
			{
				GenerateMoldings(request);
			}
		}
		else
		{
			if (request.CurrentPhase != WallMeshCreationPhase.MergeMeshes)
			{
				return;
			}
			request.CurrentPhase = WallMeshCreationPhase.Ended;
			List<CombineInstance> list = new List<CombineInstance>();
			List<int> list2 = new List<int>();
			for (int j = 0; j < request.ResultingMeshes.Count; j++)
			{
				SegmentMeshRequestResult segmentMeshRequestResult = request.ResultingMeshes[j];
				if (segmentMeshRequestResult.HasCustomMesh && (list.Count == 0 || request.SegmentMeshProfile.GetSegmentMeshByGUID(segmentMeshRequestResult.SegmentMeshGUID).CombineWithPreviousSegmentMesh))
				{
					list2.Add(j);
					list.Add(new CombineInstance
					{
						mesh = segmentMeshRequestResult.CustomMesh,
						transform = Matrix4x4.identity
					});
				}
			}
			if (list.Count < 2)
			{
				return;
			}
			Mesh mesh2 = new Mesh();
			mesh2.name = "CombinedMesh";
			mesh2.CombineMeshes(list.ToArray());
			for (int k = 0; k < request.ResultingMeshes.Count; k++)
			{
				SegmentMeshRequestResult segmentMeshRequestResult2 = request.ResultingMeshes[k];
				Object.Destroy(segmentMeshRequestResult2.CustomMesh);
				if (list2.IndexOf(k) == 0)
				{
					segmentMeshRequestResult2.CustomMesh = mesh2;
				}
				else
				{
					request.ResultingMeshes.RemoveAt(k--);
				}
			}
		}
	}

	private void FilterItemsOnSegment(SegmentMeshCreationRequest request)
	{
		if (request.ItemsOnSegment == null)
		{
			return;
		}
		for (int i = 0; i < request.ItemsOnSegment.Count; i++)
		{
			ItemObjectRoot itemObjectRoot = request.ItemsOnSegment[i];
			if (!itemObjectRoot.gameObject.activeInHierarchy || itemObjectRoot.Hole == null || !itemObjectRoot.Hole.WallHole)
			{
				request.ItemsOnSegment.RemoveAt(i);
				i--;
			}
		}
	}

	public List<ConnectedSegment> GetConnectedSegments(SegmentMeshCreationRequest request, Vector3 segmentDirectionNodeA, Vector3 segmentDirectionNodeB, NodeObject nodeA, NodeObject nodeB)
	{
		float thicknessUnits = Settings.Get<Wall>().ThicknessUnits;
		List<ConnectedSegment> list = new List<ConnectedSegment>();
		foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
		{
			if (allSegment.SegmentPoints.Count < 2)
			{
				continue;
			}
			bool flag = nodeA == allSegment.NodeA;
			bool flag2 = nodeA == allSegment.NodeB;
			bool flag3 = nodeB == allSegment.NodeA;
			bool flag4 = nodeB == allSegment.NodeB;
			if (!(flag ^ flag2 ^ flag3 ^ flag4))
			{
				continue;
			}
			bool flag5 = true;
			float segmentThickness = request.InputWidth;
			if (allSegment.SegmentType == SegmentTypes.Wall)
			{
				SegmentWallObject segmentWallObject = allSegment as SegmentWallObject;
				foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
				{
					flag5 = flag5 && wallSection.gameObject.activeInHierarchy;
				}
				segmentThickness = (float)segmentWallObject.Thickness * thicknessUnits;
			}
			if (flag5)
			{
				ConnectedSegment item = new ConnectedSegment
				{
					AToA = flag,
					AToB = flag2,
					BToA = flag3,
					BToB = flag4,
					SegmentThickness = segmentThickness
				};
				if (flag || flag3)
				{
					item.ConnectedSegmentDirection = allSegment.SegmentPoints[1] - allSegment.SegmentPoints[0];
				}
				else
				{
					item.ConnectedSegmentDirection = allSegment.SegmentPoints[allSegment.SegmentPoints.Count - 2] - allSegment.SegmentPoints[allSegment.SegmentPoints.Count - 1];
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

	private void CalculateTipPoints(SegmentMeshCreationRequest request)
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
		bool GetAdjacentConnectedSegment(out ConnectedSegment result, out bool onSameSide, bool forNodeA, bool forSideA)
		{
			bool checkNegativeAngle = (forNodeA && !forSideA) || (!forNodeA && forSideA);
			bool checkSmallestAngle = true;
			ConnectedSegment closestAdjacentSegment = default(ConnectedSegment);
			bool hasAdjacentSegment = false;
			bool flag = true;
			FindClosestAdjacentSegment();
			if (!hasAdjacentSegment)
			{
				flag = false;
				checkNegativeAngle = !checkNegativeAngle;
				checkSmallestAngle = !checkSmallestAngle;
				FindClosestAdjacentSegment();
			}
			result = closestAdjacentSegment;
			onSameSide = flag;
			return hasAdjacentSegment;
			void FindClosestAdjacentSegment()
			{
				foreach (ConnectedSegment connectedSegment in request.ConnectedSegments)
				{
					if ((!forNodeA || connectedSegment.AToA || connectedSegment.AToB) && (forNodeA || connectedSegment.BToA || connectedSegment.BToB))
					{
						float angleWithConnectedSegment = connectedSegment.AngleWithConnectedSegment;
						if (angleWithConnectedSegment != 0f && !(math.abs(angleWithConnectedSegment) >= 180f) && !(angleWithConnectedSegment > 0f && checkNegativeAngle) && (!(angleWithConnectedSegment < 0f) || checkNegativeAngle))
						{
							float num = math.abs(angleWithConnectedSegment);
							if (!hasAdjacentSegment || (checkSmallestAngle && num < math.abs(closestAdjacentSegment.AngleWithConnectedSegment)) || (!checkSmallestAngle && num > math.abs(closestAdjacentSegment.AngleWithConnectedSegment)))
							{
								hasAdjacentSegment = true;
								closestAdjacentSegment = connectedSegment;
							}
						}
					}
				}
			}
		}
		StandardPoint GetPoint(bool forSideA, bool forNodeA)
		{
			Vector3 vector = (forNodeA ? request.SegmentPoints[0] : request.SegmentPoints[request.SegmentPoints.Length - 1]);
			Vector3 vector2 = (forNodeA ? request.SegmentDirectionNodeA : request.SegmentDirectionNodeB);
			Vector3 normalized = new Vector3(vector2.z, 0f, 0f - vector2.x).normalized;
			if ((forSideA && !forNodeA) || (!forSideA && forNodeA))
			{
				normalized *= -1f;
			}
			Vector3 vector3 = normalized * request.InputWidth * 0.5f;
			if (forSideA)
			{
				request.SideADirectionOffset = vector3;
			}
			else
			{
				request.SideBDirectionOffset = vector3;
			}
			Vector3 vector4 = vector + vector3;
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
					float num2 = request.InputWidth + settings.WallMeshMaxJunctionDistance;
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
			return new StandardPoint
			{
				OriginalPoint = vector4,
				JunctionPoint = junctionPoint,
				OffsetFromBasePoint = num
			};
		}
	}

	private void CalculateHoles(SegmentMeshCreationRequest request)
	{
		if (request.IsSide3DMeshCalculated)
		{
			return;
		}
		request.IsSide3DMeshCalculated = true;
		List<Vector2> list = new List<Vector2>();
		list.Add(new float2(0f, 0f));
		list.Add(new float2(0f, 1f));
		list.Add(new float2(1f, 1f));
		list.Add(new float2(1f, 0f));
		List<List<Vector2>> list2 = new List<List<Vector2>>();
		if (request.CreateHolesForItems && request.ItemsOnSegment != null)
		{
			Vector3 position = request.NodeA.Position;
			foreach (ItemObjectRoot item in request.ItemsOnSegment)
			{
				ItemCubeTransform cubeTransform = item.CubeTransform;
				Vector3 localPosition = item.transform.localPosition;
				float num = Vector2.Distance(new Vector2(position.x, position.z), new Vector2(localPosition.x, localPosition.z)) / request.SegmentLength;
				float num2 = MathService.InverseLerp(request.InputYOffset, request.InputYOffset + request.InputHeight, localPosition.y);
				float num3 = cubeTransform.FinalSize.x / request.SegmentLength * 0.5f;
				float num4 = cubeTransform.FinalSize.y / request.InputHeight * 0.5f;
				List<Vector2> list3 = new List<Vector2>();
				list3.Add(new Vector2(num - num3, num2 - num4));
				list3.Add(new Vector2(num - num3, num2 + num4));
				list3.Add(new Vector2(num + num3, num2 + num4));
				list3.Add(new Vector2(num + num3, num2 - num4));
				list2.Add(list3);
			}
		}
		Mesh mesh = ((list2.Count == 0) ? MeshHoleUtils.GetSimpleQuadMesh() : MeshHoleUtils.GetMeshWithHoles(list, list2));
		request.Side3DMeshNormalizedVertices = mesh.vertices;
		request.Side3DMeshTriangles = mesh.triangles;
		Object.Destroy(mesh);
		if (request.CreateHolesForItems)
		{
			request.TipABlocks.Clear();
			request.TipBBlocks.Clear();
			request.TopBlocks.Clear();
			request.BottomBlocks.Clear();
			for (int i = 0; i < request.Side3DMeshTriangles.Length; i++)
			{
				int num5 = request.Side3DMeshTriangles[i];
				int num6 = ((i % 3 == 2) ? request.Side3DMeshTriangles[i - 2] : request.Side3DMeshTriangles[i + 1]);
				Vector3 vector = request.Side3DMeshNormalizedVertices[num5];
				Vector3 vector2 = request.Side3DMeshNormalizedVertices[num6];
				if (vector.x <= 0f && vector2.x <= 0f)
				{
					request.TipABlocks.Add(new float2(vector.z, vector2.z));
				}
				else if (vector.x >= 1f && vector2.x >= 1f)
				{
					request.TipBBlocks.Add(new float2(vector2.z, vector.z));
				}
				else if (vector.z >= 1f && vector2.z >= 1f)
				{
					request.TopBlocks.Add((vector.x < vector2.x) ? new float2(vector.x, vector2.x) : new float2(vector2.x, vector.x));
				}
				else if (vector.z <= 0f && vector2.z <= 0f)
				{
					request.BottomBlocks.Add((vector.x < vector2.x) ? new float2(vector.x, vector2.x) : new float2(vector2.x, vector.x));
				}
			}
		}
		request.Side3DMeshVertices = new Vector3[request.Side3DMeshNormalizedVertices.Length];
		request.Side3DMeshUVs = new Vector3[request.Side3DMeshNormalizedVertices.Length];
		Vector3 vector3 = request.SegmentPoints[0];
		Vector3 vector4 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		float num7 = math.distance(vector3, vector4);
		for (int j = 0; j < request.Side3DMeshNormalizedVertices.Length; j++)
		{
			Vector3 vector5 = request.Side3DMeshNormalizedVertices[j];
			float num8 = vector5.z * request.InputHeight;
			Vector3 vector6 = Vector3.Lerp(vector3, vector4, vector5.x);
			vector6.y += num8;
			request.Side3DMeshVertices[j] = vector6;
			request.Side3DMeshUVs[j] = new Vector2(vector5.x * num7, num8);
		}
	}

	private void CreateExtrudedShapeMesh(SegmentMeshCreationRequest request, SegmentMesh segmentMesh, MeshPart meshPart, ExtrudedShape extrudedShape)
	{
		List<Vector3> vertices = meshPart.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector3> verticesCombined = _meshPartCombined.Vertices;
		List<int> trianglesCombined = _meshPartCombined.Triangles;
		int startCombinedTriangleIndex = trianglesCombined.Count;
		List<Vector2> uvsCombined = _meshPartCombined.UVs;
		int num = (extrudedShape.SmoothShape ? extrudedShape.Points.Length : ((extrudedShape.Points.Length - 1) * 3));
		int[] startVerticeIndexes = new int[num];
		int[] endVerticeIndexes = new int[num];
		if (!request.IsCurvedSegment && request.CreateHolesForItems && request.ItemsOnSegment != null)
		{
			CalculateHoles(request);
			{
				foreach (float2 item3 in (extrudedShape.Pivot.y > 0.5f) ? request.TopBlocks : request.BottomBlocks)
				{
					float x = item3.x;
					float y = item3.y;
					float3 item = GetPositionAndDirectionAtDistance(request, x * request.SegmentLength).Item1;
					float3 item2 = GetPositionAndDirectionAtDistance(request, y * request.SegmentLength).Item1;
					CreateExtrudedShapeMeshForBlock(item, item2, x == 0f, y == 1f);
				}
				return;
			}
		}
		for (int i = 0; i < request.SegmentPoints.Length - 1; i++)
		{
			Vector3 startPosition = request.SegmentPoints[i];
			Vector3 endPosition = request.SegmentPoints[i + 1];
			CreateExtrudedShapeMeshForBlock(startPosition, endPosition, i == 0, i == request.SegmentPoints.Length - 2);
		}
		void AddTriangle(int triangleIndex)
		{
			triangles.Add(triangleIndex);
			trianglesCombined.Add(startCombinedTriangleIndex + triangleIndex);
		}
		void AddVertice(Vector3 vertice, Vector2 uv)
		{
			vertices.Add(vertice);
			verticesCombined.Add(vertice);
			uvs.Add(uv);
			uvsCombined.Add(uv);
		}
		void CreateExtrudedShapeMeshForBlock(Vector3 vector2, Vector3 vector, bool startPositionIsAtJunction, bool endPositionIsAtJunction)
		{
			Vector3 normalized = (vector - vector2).normalized;
			Vector3 vector3 = Quaternion.AngleAxis(extrudedShape.IsOnSideA ? 90f : (-90f), Vector3.up) * normalized;
			if (startPositionIsAtJunction)
			{
				vector2 = (extrudedShape.IsOnSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint);
			}
			else
			{
				vector2 += vector3 * request.InputWidth * 0.5f;
			}
			if (endPositionIsAtJunction)
			{
				vector = (extrudedShape.IsOnSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint);
			}
			else
			{
				vector += vector3 * request.InputWidth * 0.5f;
			}
			int num2 = 0;
			int num3 = 0;
			for (int j = 0; j < extrudedShape.Points.Length; j++)
			{
				_ = extrudedShape.Points[j];
				AddVertice(vector2 + vector3 * j * 0.2f + new Vector3(0f, 0.01f), Vector2.zero);
				startVerticeIndexes[num2++] = vertices.Count - 1;
				AddVertice(vector + vector3 * j * 0.2f + new Vector3(0f, 0.01f), Vector2.zero);
				endVerticeIndexes[num3++] = vertices.Count - 1;
			}
			for (int k = 0; k < extrudedShape.Points.Length - 1; k++)
			{
				int num4 = (extrudedShape.SmoothShape ? k : (k * 2));
				AddTriangle(startVerticeIndexes[num4]);
				AddTriangle(endVerticeIndexes[num4]);
				AddTriangle(startVerticeIndexes[num4 + 1]);
				AddTriangle(endVerticeIndexes[num4]);
				AddTriangle(endVerticeIndexes[num4 + 1]);
				AddTriangle(startVerticeIndexes[num4 + 1]);
			}
		}
	}

	private void CreateSideMeshes(SegmentMeshCreationRequest request, MeshPart meshPart, bool forSideA)
	{
		CalculateHoles(request);
		int num = request.Side3DMeshVertices.Length;
		List<Vector3> vertices = _meshPartCombined.Vertices;
		Vector3[] side3DMeshUVs = request.Side3DMeshUVs;
		List<Vector2> uVs = _meshPartCombined.UVs;
		Vector3 vector = new Vector3(request.SegmentDirectionNodeA.z, 0f, 0f - request.SegmentDirectionNodeA.x).normalized * request.InputWidth * 0.5f;
		for (int i = 0; i < num; i++)
		{
			Vector3 item = request.Side3DMeshVertices[i] + vector * (forSideA ? 1f : (-1f));
			Vector3 vector2 = request.Side3DMeshNormalizedVertices[i];
			if (forSideA)
			{
				if (vector2.x <= 0f)
				{
					item += (Vector3)request.SegmentDirectionNodeA * request.PointASideA.OffsetFromBasePoint;
				}
				else if (vector2.x >= 1f)
				{
					item += (Vector3)request.SegmentDirectionNodeB * request.PointBSideA.OffsetFromBasePoint;
				}
			}
			else if (vector2.x <= 0f)
			{
				item += (Vector3)request.SegmentDirectionNodeA * request.PointASideB.OffsetFromBasePoint;
			}
			else if (vector2.x >= 1f)
			{
				item += (Vector3)request.SegmentDirectionNodeB * request.PointBSideB.OffsetFromBasePoint;
			}
			meshPart.Vertices.Add(item);
			vertices.Add(item);
			Vector3 vector3 = side3DMeshUVs[i];
			meshPart.UVs.Add(vector3);
			uVs.Add(vector3);
		}
		int num2 = request.Side3DMeshTriangles.Length;
		List<int> triangles = _meshPartCombined.Triangles;
		if (forSideA)
		{
			for (int j = 0; j < num2; j++)
			{
				meshPart.Triangles.Add(request.Side3DMeshTriangles[j]);
				triangles.Add(request.Side3DMeshTriangles[j]);
			}
			return;
		}
		for (int k = 0; k < num2; k += 3)
		{
			meshPart.Triangles.Add(request.Side3DMeshTriangles[k + 2]);
			meshPart.Triangles.Add(request.Side3DMeshTriangles[k + 1]);
			meshPart.Triangles.Add(request.Side3DMeshTriangles[k]);
			triangles.Add(request.Side3DMeshTriangles[k + 2] + num);
			triangles.Add(request.Side3DMeshTriangles[k + 1] + num);
			triangles.Add(request.Side3DMeshTriangles[k] + num);
		}
	}

	private void CalculateCurvedSegmentFoldPoints(SegmentMeshCreationRequest request)
	{
		if (request.IsCurvedSegment)
		{
			request.CurvedSegmentFoldPointsSideA = new List<Vector3>();
			request.CurvedSegmentFoldPointsSideB = new List<Vector3>();
			for (int i = 0; i < request.SegmentPoints.Length - 2; i++)
			{
				Vector3 vector = request.SegmentPoints[i + 1];
				float3 obj = math.normalize(request.SegmentPoints[i + 1] - request.SegmentPoints[i]);
				float3 float5 = math.normalize(request.SegmentPoints[i + 2] - request.SegmentPoints[i + 1]);
				float3 float6 = (obj + float5) * 0.5f;
				Vector3 vector2 = new Vector3(float6.z, 0f, 0f - float6.x).normalized * request.InputWidth * 0.5f;
				request.CurvedSegmentFoldPointsSideA.Add(vector + vector2);
				request.CurvedSegmentFoldPointsSideB.Add(vector - vector2);
			}
		}
	}

	private void CreateCurvedSideMesh(SegmentMeshCreationRequest request, MeshPart meshPart, bool forSideA)
	{
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPart.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = new Vector3(0f, request.InputHeight, 0f);
		float num = 0f;
		for (int i = 0; i < request.SegmentPoints.Length - 1; i++)
		{
			bool num2 = i == 0;
			bool flag = i == request.SegmentPoints.Length - 2;
			Vector3 vector2 = ((!num2) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i - 1] : request.CurvedSegmentFoldPointsSideB[i - 1]) : (forSideA ? request.PointASideA.JunctionPoint : request.PointASideB.JunctionPoint));
			Vector3 vector3 = ((!flag) ? (forSideA ? request.CurvedSegmentFoldPointsSideA[i] : request.CurvedSegmentFoldPointsSideB[i]) : (forSideA ? request.PointBSideA.JunctionPoint : request.PointBSideB.JunctionPoint));
			float y = 0f;
			float inputHeight = request.InputHeight;
			if (i == 0)
			{
				AddVertice(vector2);
				AddVertice(vector2 + vector);
				AddUVs(new Vector2(num, y));
				AddUVs(new Vector2(num, inputHeight));
			}
			AddVertice(vector3);
			AddVertice(vector3 + vector);
			num += Vector3.Distance(vector2, vector3);
			AddUVs(new Vector2(num, y));
			AddUVs(new Vector2(num, inputHeight));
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

	private void CreateTipMesh(SegmentMeshCreationRequest request, MeshPart meshPart, bool forSideA)
	{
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
				float y = item.x * request.InputHeight;
				float y2 = item.y * request.InputHeight;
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

	private void CreateTopMesh(SegmentMeshCreationRequest request, FlatSurfaceWithJoint flatSurfaceWithJointData, MeshPart meshPart, bool forSideA)
	{
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPart.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = request.SegmentPoints[0];
		Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		Vector3 vector3 = new Vector3(0f, request.InputHeight + flatSurfaceWithJointData.HeightOffset, 0f);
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

	private void CreateCurvedTopMesh(SegmentMeshCreationRequest request, FlatSurfaceWithJoint flatSurfaceWithJointData, MeshPart meshPart, bool forSideA)
	{
		MeshPart meshPartCombined = _meshPartCombined;
		List<Vector3> vertices = meshPart.Vertices;
		List<Vector3> combinedMeshPartVertices = meshPartCombined.Vertices;
		List<int> triangles = meshPart.Triangles;
		List<int> combinedMeshPartTriangles = meshPartCombined.Triangles;
		int currentVerticeIndex = 0;
		int combinedCurrentVerticeIndex = 0;
		List<Vector2> uvs = meshPart.UVs;
		List<Vector2> combinedMeshPartUVs = meshPartCombined.UVs;
		Vector3 vector = request.SegmentPoints[0];
		Vector3 vector2 = request.SegmentPoints[request.SegmentPoints.Length - 1];
		Vector3 vector3 = new Vector3(0f, request.InputHeight + flatSurfaceWithJointData.HeightOffset, 0f);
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

	private (float3, float3) GetPositionAndDirectionAtDistance(SegmentMeshCreationRequest request, float curveDistance)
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

	private void GenerateMoldings(SegmentMeshCreationRequest request)
	{
	}

	protected override bool IsCompleted(SegmentMeshCreationRequest request)
	{
		return request.CurrentPhase == WallMeshCreationPhase.Ended;
	}
}
