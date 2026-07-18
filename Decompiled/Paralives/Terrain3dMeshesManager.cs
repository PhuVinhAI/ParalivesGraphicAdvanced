using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class Terrain3dMeshesManager : MonoBehaviour
{
	public Material GrassMaterial0;

	[NonSerialized]
	public Vector3 LastCameraPosition;

	[NonSerialized]
	public Vector3 LastCameraLookAtPosition;

	[NonSerialized]
	public float LastCameraZoomLevel;

	private Dictionary<int2, ChunkTerrain3DMeshList> _terrain3DMeshVisualsChunks = new Dictionary<int2, ChunkTerrain3DMeshList>();

	public Queue<TerrainChunkItem> TerrainChunkItemsToUpdate = new Queue<TerrainChunkItem>();

	public static Terrain3dMeshesManager Instance { get; private set; }

	public bool IsTerrain3dMeshesHidden { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public void ClearTerrain3DMeshVisuals()
	{
		_terrain3DMeshVisualsChunks.Clear();
	}

	public void Render3dMeshes(Camera camera, Vector3 currentCameraLookTarget)
	{
		ShadowCastingMode castShadows = (Settings.Get<Setting.Terrain>().CastShadows ? ShadowCastingMode.On : ShadowCastingMode.Off);
		foreach (KeyValuePair<int2, ChunkTerrain3DMeshList> terrain3DMeshVisualsChunk in _terrain3DMeshVisualsChunks)
		{
			terrain3DMeshVisualsChunk.Value.Material.SetVector("_CameraGroundTarget", currentCameraLookTarget);
			foreach (KeyValuePair<ulong, Terrain3DMeshList> terrain3DMeshVisual in terrain3DMeshVisualsChunk.Value.Terrain3DMeshVisuals)
			{
				for (int i = 0; i < terrain3DMeshVisual.Value.RenderingTransforms.Count; i++)
				{
					int num = ((i == terrain3DMeshVisual.Value.RenderingTransforms.Count - 1) ? terrain3DMeshVisual.Value.RenderingTransformsArrayCount : 1023);
					if (num != 0)
					{
						Graphics.DrawMeshInstanced(terrain3DMeshVisual.Value.Mesh, 0, terrain3DMeshVisualsChunk.Value.Material, terrain3DMeshVisual.Value.RenderingTransforms[i], num, terrain3DMeshVisual.Value.MaterialPropertyBlock, castShadows, receiveShadows: true, 0, camera);
					}
				}
			}
		}
	}

	private void OnDrawGizmos()
	{
		_ = TerrainManager.Instance == null;
	}

	private static void DrawGizmosMaterial(TerrainManager terrainManager)
	{
		float num = terrainManager.Chunks.HeightMapsPointSpacing * (float)terrainManager.Chunks.HeightMapsPointCount;
		float heightMapsPointSpacing = terrainManager.Chunks.HeightMapsPointSpacing;
		foreach (TerrainChunkItem chunk in terrainManager.Chunks)
		{
			byte[] terrainMaterial = chunk.AssetData.TerrainMaterial;
			if (terrainMaterial == null || chunk.AssetData.IndexCoords.x >= 1 || chunk.AssetData.IndexCoords.y >= 1)
			{
				continue;
			}
			for (int i = 0; i < terrainManager.Chunks.HeightMapsPointCount; i++)
			{
				for (int j = 0; j < terrainManager.Chunks.HeightMapsPointCount; j++)
				{
					byte b = terrainMaterial[i + j * terrainManager.Chunks.HeightMapsPointCount];
					if (b == 0)
					{
						Gizmos.color = Color.black;
					}
					else
					{
						Gizmos.color = Color.HSVToRGB((float)new System.Random(b).NextDouble(), 1f, 1f);
					}
					Gizmos.DrawSphere(new Vector3((float)i * heightMapsPointSpacing + (float)chunk.Chunk.IndexCoords.x * num, 0f, (float)j * heightMapsPointSpacing + (float)chunk.Chunk.IndexCoords.y * num), 0.1f);
				}
			}
		}
	}

	private void DrawGizmosChunkVisibility(TerrainManager terrainManager)
	{
		float num = terrainManager.Chunks.HeightMapsPointSpacing * (float)terrainManager.Chunks.HeightMapsPointCount;
		foreach (KeyValuePair<int2, ChunkTerrain3DMeshList> terrain3DMeshVisualsChunk in _terrain3DMeshVisualsChunks)
		{
			Gizmos.color = VisibilityStatesToGizmosColor(terrain3DMeshVisualsChunk.Value.VisibilityState);
			Gizmos.DrawCube(new Vector3(((float)terrain3DMeshVisualsChunk.Key.x + 0.5f) * num, 0f, ((float)terrain3DMeshVisualsChunk.Key.y + 0.5f) * num), new Vector3(num, 0.1f, num));
		}
	}

	private Color VisibilityStatesToGizmosColor(ChunkTerrain3DMeshList.VisibilityStates state)
	{
		return state switch
		{
			ChunkTerrain3DMeshList.VisibilityStates.ForcedVisibleFromDistance => new Color(0f, 0.5f, 0f, 0.5f), 
			ChunkTerrain3DMeshList.VisibilityStates.HiddenFromChunkDistance => new Color(0.5f, 0f, 0f, 0.5f), 
			ChunkTerrain3DMeshList.VisibilityStates.HiddenFromFrustum => new Color(0.5f, 0.25f, 0f, 0.5f), 
			ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckDistanceOnly => new Color(0f, 0f, 0.5f, 0.5f), 
			ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckFrustumOnly => new Color(0f, 0.25f, 0.5f, 0.5f), 
			_ => new Color(0.5f, 0.5f, 0f, 0.5f), 
		};
	}

	private void DrawGizmosTerrainVisuals()
	{
		foreach (KeyValuePair<int2, ChunkTerrain3DMeshList> terrain3DMeshVisualsChunk in _terrain3DMeshVisualsChunks)
		{
			KeyValuePair<ulong, Terrain3DMeshList> keyValuePair = terrain3DMeshVisualsChunk.Value.Terrain3DMeshVisuals.FirstOrDefault();
			if (keyValuePair.Key == 0L)
			{
				continue;
			}
			Terrain3DMeshList.StartEndIndex[] distanceOcclusionPositions = keyValuePair.Value.DistanceOcclusionPositions;
			for (int i = 0; i < distanceOcclusionPositions.Length; i++)
			{
				Terrain3DMeshList.StartEndIndex startEndIndex = distanceOcclusionPositions[i];
				Vector3 vector = new Vector3(startEndIndex.Position.x, 3f, startEndIndex.Position.y);
				Gizmos.color = Color.HSVToRGB(UnityEngine.Random.Range(0f, 1f), 1f, 1f);
				for (int j = startEndIndex.AllMatrixStartIndex; j <= startEndIndex.AllMatrixEndIndex; j++)
				{
					Vector4 column = keyValuePair.Value.AllMatrix[j].GetColumn(3);
					Gizmos.DrawLine(vector, new Vector3(column.x, 0f, column.z));
				}
			}
		}
	}

	public void CreateTerrain3DMeshVisualsForChunk(TerrainChunkItem terrainChunk, Terrain3DMeshRenderingQuality renderingQuality)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		terrainChunk.IsTerrain3dMeshesDirty = false;
		terrainChunk.IsMeshesVisiblityDirty = true;
		Result result = Result.Ok();
		TerrainManager instance = TerrainManager.Instance;
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		int heightMapsPointCount = instance.Chunks.HeightMapsPointCount;
		float heightMapsPointSpacing = instance.Chunks.HeightMapsPointSpacing;
		if (!_terrain3DMeshVisualsChunks.ContainsKey(terrainChunk.Chunk.IndexCoords))
		{
			_terrain3DMeshVisualsChunks[terrainChunk.Chunk.IndexCoords] = new ChunkTerrain3DMeshList();
		}
		ChunkTerrain3DMeshList chunkTerrain3DMeshList = _terrain3DMeshVisualsChunks[terrainChunk.Chunk.IndexCoords];
		chunkTerrain3DMeshList.VisibilityState = ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheck;
		if (chunkTerrain3DMeshList.Material != null)
		{
			UnityEngine.Object.Destroy(chunkTerrain3DMeshList.Material);
		}
		float a = Mathf.Max(renderingQuality.MaxiumumRenderingDistanceForLow, renderingQuality.MaxiumumRenderingDistanceForMedium);
		a = Mathf.Max(a, renderingQuality.MaxiumumRenderingDistanceForFar);
		if (a == -1f)
		{
			a = 10000f;
		}
		Material material = CreateMaterialForChunk(terrainChunk, terrain, heightMapsPointCount, heightMapsPointSpacing, a);
		chunkTerrain3DMeshList.Material = material;
		chunkTerrain3DMeshList.Terrain3DMeshVisuals.Clear();
		for (int i = 0; i < heightMapsPointCount; i++)
		{
			for (int j = 0; j < heightMapsPointCount; j++)
			{
				int num = i + terrainChunk.Chunk.IndexCoords.x * heightMapsPointCount;
				int num2 = j + terrainChunk.Chunk.IndexCoords.y * heightMapsPointCount;
				float heightAtHeightMapPosition = instance.GetHeightAtHeightMapPosition(num, num2);
				Vector3 vector = new Vector3((float)num * instance.Chunks.HeightMapsPointSpacing, heightAtHeightMapPosition, (float)num2 * heightMapsPointSpacing);
				int terrainMaterialtAt = instance.GetTerrainMaterialtAt(num, num2);
				Terrain3DMeshItem terrain3DMeshByGUID = terrain.GetTerrain3DMeshByGUID((byte)terrainMaterialtAt);
				if (terrain3DMeshByGUID == null)
				{
					result = result.CombineWith(Result.Fail($"Terrain Material of Unique Byte Identifier \"{terrainMaterialtAt}\" not found in the terrain settings"));
					continue;
				}
				UnityEngine.Random.InitState(num + num2 * heightMapsPointCount);
				if (terrain3DMeshByGUID.TerrainVisuals == null)
				{
					continue;
				}
				for (int k = 0; k < terrain3DMeshByGUID.TerrainVisuals.Length; k++)
				{
					Terrain3DMeshVisual terrain3DMeshVisual = terrain3DMeshByGUID.TerrainVisuals[k];
					if (!terrain3DMeshVisual.Enabled)
					{
						continue;
					}
					if (terrain3DMeshVisual.MeshGUID == 0L)
					{
						string message = $"Terrain Material {terrain3DMeshByGUID.DisplayName}(UniqueByteIdentifier:{terrain3DMeshByGUID.UniqueByteIdentifier}) Has errors on terrainVisual index {k} : Missing Mesh definition. Please assign a mesh to this terrain material in the settings.\n";
						result = result.CombineWith(Result.Fail(message));
						continue;
					}
					float num3 = ((terrain3DMeshVisual.PerlinNoiseScale <= 0f) ? 0f : Mathf.PerlinNoise((float)num * terrain3DMeshVisual.PerlinNoiseScale, (float)num2 * terrain3DMeshVisual.PerlinNoiseScale));
					if (!(num3 > 0f) || (!(num3 < terrain3DMeshVisual.PerlinRangeStart) && !(num3 > terrain3DMeshVisual.PerlinRangeEnd)))
					{
						Vector3 eulerRotation = new Vector3(UnityEngine.Random.Range(terrain3DMeshVisual.MinRotation.x, terrain3DMeshVisual.MaxRotation.x), UnityEngine.Random.Range(terrain3DMeshVisual.MinRotation.y, terrain3DMeshVisual.MaxRotation.y), UnityEngine.Random.Range(terrain3DMeshVisual.MinRotation.z, terrain3DMeshVisual.MaxRotation.z));
						Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * heightMapsPointSpacing * terrain3DMeshVisual.MaxRadiusRatioOffset;
						Vector3 scale = Vector3.one * UnityEngine.Random.Range(terrain3DMeshVisual.MinScale, terrain3DMeshVisual.MaxScale);
						AddTerrain3DMeshToCullingLists(chunkTerrain3DMeshList, terrain3DMeshVisual, vector + new Vector3(randomOffset.x, 0f, randomOffset.y), eulerRotation, randomOffset, scale, 1024);
					}
				}
			}
		}
		foreach (KeyValuePair<ulong, Terrain3DMeshList> terrain3DMeshVisual2 in chunkTerrain3DMeshList.Terrain3DMeshVisuals)
		{
			List<IGrouping<int2, (Matrix4x4, int2)>> list = (from matrix in terrain3DMeshVisual2.Value.AllMatrix
				select (matrix: matrix, MatrixToGroupedPosition(matrix, renderingQuality.GroupingSize)) into x
				group x by x.Item2).ToList();
			terrain3DMeshVisual2.Value.DistanceOcclusionPositions = new Terrain3DMeshList.StartEndIndex[list.Count];
			terrain3DMeshVisual2.Value.AllMatrixArray = list.SelectMany((IGrouping<int2, (Matrix4x4 matrix, int2)> x) => x.Select(((Matrix4x4 matrix, int2) y) => y.matrix)).ToArray();
			int num4 = 0;
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				IGrouping<int2, (Matrix4x4, int2)> grouping = list[num5];
				int num6 = grouping.Count();
				Terrain3DMeshList.StartEndIndex startEndIndex = new Terrain3DMeshList.StartEndIndex
				{
					AllMatrixStartIndex = num4,
					AllMatrixEndIndex = num4 + num6 - 1,
					Position = grouping.Key
				};
				terrain3DMeshVisual2.Value.DistanceOcclusionPositions[num5] = startEndIndex;
				num4 += num6;
			}
		}
		if (result.Failure)
		{
			UnityEngine.Debug.LogError(result.Error);
		}
		stopwatch.Stop();
	}

	private int2 MatrixToGroupedPosition(Matrix4x4 matrix, float division)
	{
		return new int2((int)((float)Mathf.RoundToInt(matrix.m03 / division) * division), (int)((float)Mathf.RoundToInt(matrix.m23 / division) * division));
	}

	public void UpdateTerrain3dMeshesVisibility(TerrainChunkItem terrainChunk, Camera camera, Vector3 cameraLookTarget, Terrain3DMeshRenderingQuality renderingQuality, int2 heightRange)
	{
		if (_terrain3DMeshVisualsChunks.TryGetValue(terrainChunk.Chunk.IndexCoords, out var value))
		{
			terrainChunk.IsMeshesVisiblityDirty = false;
			ChunkTerrain3DMeshList.VisibilityStates chunkNextVisibilityState = GetChunkNextVisibilityState(terrainChunk.AssetData.IndexCoords, camera, cameraLookTarget, renderingQuality, heightRange);
			if (ApplyNextVisililityStateAndReturnIfTransformsAreDirty(value, chunkNextVisibilityState))
			{
				CalculateRenderingTransforms(value, cameraLookTarget, camera, renderingQuality, heightRange);
			}
		}
	}

	private static ChunkTerrain3DMeshList.VisibilityStates GetChunkNextVisibilityState(int2 terrainChunkIndexCoords, Camera camera, Vector3 cameraLookTarget, Terrain3DMeshRenderingQuality renderingQuality, int2 heightRange)
	{
		int num = Mathf.CeilToInt(TerrainManager.Instance.Chunks.HeightMapsPointSpacing * (float)TerrainManager.Instance.Chunks.HeightMapsPointCount * Mathf.Sqrt(2f));
		float a = Mathf.Max(renderingQuality.MaxiumumRenderingDistanceForLow, renderingQuality.MaxiumumRenderingDistanceForMedium);
		a = Mathf.Max(a, renderingQuality.MaxiumumRenderingDistanceForFar);
		bool flag = (float)num < a;
		if (!flag && a != -1f)
		{
			a = Math.Max(num, a);
		}
		float num2 = a * a;
		float num3 = TerrainManager.Instance.Chunks.HeightMapsPointSpacing * (float)TerrainManager.Instance.Chunks.HeightMapsPointCount;
		Vector3 vector = new Vector3((float)terrainChunkIndexCoords.x * num3, 0f, (float)terrainChunkIndexCoords.y * num3);
		Vector3 vector2 = new Vector3((float)(terrainChunkIndexCoords.x + 1) * num3, 0f, (float)terrainChunkIndexCoords.y * num3);
		Vector3 vector3 = new Vector3((float)terrainChunkIndexCoords.x * num3, 0f, (float)(terrainChunkIndexCoords.y + 1) * num3);
		Vector3 vector4 = new Vector3((float)(terrainChunkIndexCoords.x + 1) * num3, 0f, (float)(terrainChunkIndexCoords.y + 1) * num3);
		bool flag2 = false;
		if (a != -1f)
		{
			float num4 = Vector3.SqrMagnitude(new Vector2(cameraLookTarget.x - vector.x, cameraLookTarget.z - vector.z));
			float num5 = Vector3.SqrMagnitude(new Vector2(cameraLookTarget.x - vector2.x, cameraLookTarget.z - vector2.z));
			float num6 = Vector3.SqrMagnitude(new Vector2(cameraLookTarget.x - vector3.x, cameraLookTarget.z - vector3.z));
			float num7 = Vector3.SqrMagnitude(new Vector2(cameraLookTarget.x - vector4.x, cameraLookTarget.z - vector4.z));
			int num8 = ((num4 <= num2) ? 1 : ((0f + num5 <= num2) ? 1 : ((0f + num6 <= num2) ? 1 : ((0f + num7 <= num2) ? 1 : 0))));
			if (num8 == 0)
			{
				return ChunkTerrain3DMeshList.VisibilityStates.HiddenFromChunkDistance;
			}
			if (flag && num8 >= 4)
			{
				flag2 = true;
			}
		}
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
		int num9 = heightRange.y - heightRange.x;
		float y = (float)num9 / 2f + (float)heightRange.x;
		Bounds bounds = new Bounds(new Vector3((vector.x + vector2.x) / 2f, y, (vector.z + vector3.z) / 2f), new Vector3(num3, num9, num3));
		int num10 = 0;
		if (GeometryUtility.TestPlanesAABB(planes, bounds))
		{
			Bounds bounds2 = new Bounds(new Vector3(vector.x, y, (vector.z + vector3.z) / 2f), new Vector3(0.1f, num9, num3));
			Bounds bounds3 = new Bounds(new Vector3(vector2.x, y, (vector2.z + vector4.z) / 2f), new Vector3(0.1f, num9, num3));
			Bounds bounds4 = new Bounds(new Vector3((vector.x + vector2.x) / 2f, y, vector.z), new Vector3(num3, num9, 0.1f));
			Bounds bounds5 = new Bounds(new Vector3((vector3.x + vector4.x) / 2f, y, vector3.z), new Vector3(num3, num9, 0.1f));
			if (GeometryUtility.TestPlanesAABB(planes, bounds2))
			{
				num10++;
			}
			if (GeometryUtility.TestPlanesAABB(planes, bounds3))
			{
				num10++;
			}
			if (GeometryUtility.TestPlanesAABB(planes, bounds4))
			{
				num10++;
			}
			if (GeometryUtility.TestPlanesAABB(planes, bounds5))
			{
				num10++;
			}
		}
		if (num10 == 0)
		{
			return ChunkTerrain3DMeshList.VisibilityStates.HiddenFromFrustum;
		}
		if (num10 >= 4)
		{
			if (flag2 || a == -1f)
			{
				return ChunkTerrain3DMeshList.VisibilityStates.ForcedVisibleFromDistance;
			}
			return ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckDistanceOnly;
		}
		if (a == -1f)
		{
			return ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckFrustumOnly;
		}
		if (!flag2)
		{
			return ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheck;
		}
		return ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckFrustumOnly;
	}

	private static bool VisibleInCamera(Camera camera, Vector3 point, float epsilum = 0f)
	{
		Vector3 vector = camera.WorldToViewportPoint(point);
		if (vector.z > 0f - epsilum && vector.x >= 0f - epsilum && vector.x <= 1f + epsilum && vector.y >= 0f - epsilum)
		{
			return vector.y <= 1f + epsilum;
		}
		return false;
	}

	private static bool ApplyNextVisililityStateAndReturnIfTransformsAreDirty(ChunkTerrain3DMeshList chunkMeshesList, ChunkTerrain3DMeshList.VisibilityStates nextVisibilityState)
	{
		switch (nextVisibilityState)
		{
		case ChunkTerrain3DMeshList.VisibilityStates.ForcedVisibleFromDistance:
		{
			bool result = chunkMeshesList.VisibilityState != ChunkTerrain3DMeshList.VisibilityStates.ForcedVisibleFromDistance;
			chunkMeshesList.VisibilityState = ChunkTerrain3DMeshList.VisibilityStates.ForcedVisibleFromDistance;
			return result;
		}
		case ChunkTerrain3DMeshList.VisibilityStates.HiddenFromChunkDistance:
		{
			bool num2 = !chunkMeshesList.IsForcedHidden;
			chunkMeshesList.VisibilityState = ChunkTerrain3DMeshList.VisibilityStates.HiddenFromChunkDistance;
			if (num2)
			{
				foreach (KeyValuePair<ulong, Terrain3DMeshList> terrain3DMeshVisual in chunkMeshesList.Terrain3DMeshVisuals)
				{
					terrain3DMeshVisual.Value.RenderingTransforms.Clear();
					terrain3DMeshVisual.Value.RenderingTransformsArrayCount = 0;
				}
			}
			return false;
		}
		case ChunkTerrain3DMeshList.VisibilityStates.HiddenFromFrustum:
		{
			bool num = !chunkMeshesList.IsForcedHidden;
			chunkMeshesList.VisibilityState = ChunkTerrain3DMeshList.VisibilityStates.HiddenFromFrustum;
			if (num)
			{
				foreach (KeyValuePair<ulong, Terrain3DMeshList> terrain3DMeshVisual2 in chunkMeshesList.Terrain3DMeshVisuals)
				{
					terrain3DMeshVisual2.Value.RenderingTransforms.Clear();
					terrain3DMeshVisual2.Value.RenderingTransformsArrayCount = 0;
				}
			}
			return false;
		}
		default:
			chunkMeshesList.VisibilityState = nextVisibilityState;
			return true;
		}
	}

	private void CalculateRenderingTransforms(ChunkTerrain3DMeshList chunkMeshesList, Vector3 cameraLookTarget, Camera camera, Terrain3DMeshRenderingQuality renderingQuality, int2 heightRange)
	{
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		Stopwatch stopwatch3 = new Stopwatch();
		Stopwatch stopwatch4 = new Stopwatch();
		float num = renderingQuality.MaxiumumRenderingDistanceForLow * renderingQuality.MaxiumumRenderingDistanceForLow;
		float num2 = renderingQuality.MaxiumumRenderingDistanceForMedium * renderingQuality.MaxiumumRenderingDistanceForMedium;
		float num3 = renderingQuality.MaxiumumRenderingDistanceForFar * renderingQuality.MaxiumumRenderingDistanceForFar;
		float groupingSize = renderingQuality.GroupingSize;
		int2 int5 = new int2((int)cameraLookTarget.x, (int)cameraLookTarget.z);
		bool flag = chunkMeshesList.VisibilityState == ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckFrustumOnly || chunkMeshesList.VisibilityState == ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheck;
		bool flag2 = chunkMeshesList.VisibilityState == ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheckDistanceOnly || chunkMeshesList.VisibilityState == ChunkTerrain3DMeshList.VisibilityStates.PerTransformCheck;
		Plane[] planes = null;
		if (flag)
		{
			planes = GeometryUtility.CalculateFrustumPlanes(camera);
		}
		foreach (KeyValuePair<ulong, Terrain3DMeshList> terrain3DMeshVisual in chunkMeshesList.Terrain3DMeshVisuals)
		{
			for (int num4 = terrain3DMeshVisual.Value.RenderingTransforms.Count - 1; num4 >= 1; num4--)
			{
				terrain3DMeshVisual.Value.RenderingTransforms.RemoveAt(num4);
			}
			terrain3DMeshVisual.Value.RenderingTransformsArrayCount = 0;
			float num5 = terrain3DMeshVisual.Value.RenderDistance switch
			{
				Terrain3DMeshVisualRenderDistance.Low => num, 
				Terrain3DMeshVisualRenderDistance.Medium => num2, 
				Terrain3DMeshVisualRenderDistance.Far => num3, 
				_ => -1f, 
			};
			Terrain3DMeshList.StartEndIndex[] distanceOcclusionPositions = terrain3DMeshVisual.Value.DistanceOcclusionPositions;
			for (int i = 0; i < distanceOcclusionPositions.Length; i++)
			{
				Terrain3DMeshList.StartEndIndex startEndIndex = distanceOcclusionPositions[i];
				if (flag2 && num5 > 0f)
				{
					stopwatch.Start();
					int2 int6 = int5 - startEndIndex.Position;
					int num6 = int6.x * int6.x + int6.y * int6.y;
					stopwatch.Stop();
					if ((float)num6 > num5)
					{
						continue;
					}
				}
				if (flag)
				{
					stopwatch2.Start();
					int num7 = heightRange.y - heightRange.x;
					float y = (float)num7 / 2f + (float)heightRange.x;
					Bounds bounds = new Bounds(new Vector3((float)startEndIndex.Position.x + groupingSize / 2f, y, (float)startEndIndex.Position.y + groupingSize / 2f), new Vector3(groupingSize, num7, groupingSize));
					bool num8 = GeometryUtility.TestPlanesAABB(planes, bounds);
					stopwatch2.Stop();
					if (!num8)
					{
						continue;
					}
				}
				stopwatch3.Start();
				for (int j = startEndIndex.AllMatrixStartIndex; j <= startEndIndex.AllMatrixEndIndex; j++)
				{
					Matrix4x4 matrix4x = terrain3DMeshVisual.Value.AllMatrixArray[j];
					if (terrain3DMeshVisual.Value.RenderingTransforms.Count == 0 || terrain3DMeshVisual.Value.RenderingTransformsArrayCount == 1023)
					{
						stopwatch4.Start();
						terrain3DMeshVisual.Value.RenderingTransforms.Add(new Matrix4x4[1024]);
						terrain3DMeshVisual.Value.RenderingTransformsArrayCount = 0;
						stopwatch4.Stop();
					}
					terrain3DMeshVisual.Value.RenderingTransforms[terrain3DMeshVisual.Value.RenderingTransforms.Count - 1][terrain3DMeshVisual.Value.RenderingTransformsArrayCount++] = matrix4x;
				}
				stopwatch3.Stop();
			}
		}
	}

	private Material CreateMaterialForChunk(TerrainChunkItem terrainChunk, Setting.Terrain terrainSettings, int terrainPointCount, float terrainPointSpacing, float maximumViewDistance)
	{
		Material material = UnityEngine.Object.Instantiate(GrassMaterial0);
		material.mainTexture = AssetManager.Instance.GetTexture(terrainSettings.Terrain3DMeshesTexture);
		material.SetVector("_LocalTerrainFootPrintPosition", default(Vector2));
		material.SetTexture("_TerrainHeightMapTexture", terrainChunk.AssetData.TerrainHeightMapTexture);
		material.SetTexture("_TerrainMaterialMaskingTexture", terrainChunk.AssetData.TerrainMaterialMaskingTexture);
		material.SetTexture("_FirstFloorUnderGroundHeightTexture", terrainChunk.AssetData.TerrainFirstFloorUnderGroundTexture);
		material.SetVector("_ChunkCoordinates", new Vector2(terrainChunk.Chunk.IndexCoords.x, terrainChunk.Chunk.IndexCoords.y));
		material.SetFloat("_PointCount", terrainPointCount);
		material.SetFloat("_PointSpacing", terrainPointSpacing);
		material.SetVector("_TerrainHeightMinMaxRange", new Vector2((float)terrainSettings.TerrainMinHeight - 0.1f, (float)terrainSettings.TerrainMaxHeight + 0.1f));
		material.SetVector("_WindMovementSpeed", new Vector4(terrainSettings.WindMovementSpeed.x, terrainSettings.WindMovementSpeed.y));
		material.SetFloat("_MaximumViewDistance", maximumViewDistance);
		float num = 1f / (float)(terrainPointCount + 2);
		float num2 = 1f / (float)(terrainPointCount + 2);
		Vector4 value = new Vector4(num, 1f - num, num2, 1f - num2);
		material.SetVector("_TerrainHoleMaskRemap", value);
		return material;
	}

	private Result AddTerrain3DMeshToCullingLists(ChunkTerrain3DMeshList chunkMeshesList, Terrain3DMeshVisual terrain3DMeshVisual, Vector3 position, Vector3 eulerRotation, Vector2 randomOffset, Vector3 scale, int subArraySize)
	{
		ulong gUID = terrain3DMeshVisual.GUID;
		if (!chunkMeshesList.Terrain3DMeshVisuals.TryGetValue(gUID, out var value))
		{
			Mesh mesh = AssetManager.Instance.GetMesh(terrain3DMeshVisual.MeshGUID);
			if (mesh == null)
			{
				return Result.Fail($"Mesh {terrain3DMeshVisual.MeshGUID} not found.");
			}
			value = new Terrain3DMeshList
			{
				Mesh = mesh,
				RenderDistance = terrain3DMeshVisual.RenderDistance
			};
			value.MaterialPropertyBlock.SetFloat("_WindStrength", terrain3DMeshVisual.WindStrength);
			value.MaterialPropertyBlock.SetFloat("_ColorSpotsScale", terrain3DMeshVisual.ColorSpotsScale);
			value.MaterialPropertyBlock.SetFloat("_ColorSpotsIntensity", terrain3DMeshVisual.ColorSpotsIntensity);
			chunkMeshesList.Terrain3DMeshVisuals[gUID] = value;
		}
		Matrix4x4 item = default(Matrix4x4);
		item.SetTRS(position, Quaternion.Euler(eulerRotation), scale);
		value.AllMatrix.Add(item);
		return Result.Ok();
	}
}
