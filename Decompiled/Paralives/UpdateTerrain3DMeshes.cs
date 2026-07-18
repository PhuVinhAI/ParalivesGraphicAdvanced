using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateTerrain3DMeshes : ParaSystemBase
{
	public static DebugStopWatch _stopWatch;

	public override void Update()
	{
		Shader.SetGlobalFloat("_FoliageMovementIntensitySetting", Settings.Get<Accessibility>().FoliageMovementIntensity * 0.01f);
		Terrain3dMeshesManager instance = Terrain3dMeshesManager.Instance;
		if (instance.IsTerrain3dMeshesHidden)
		{
			return;
		}
		Video video = Settings.Get<Video>();
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		if (video.GrassAndTerrain3DMeshRenderingDistance == 0L)
		{
			return;
		}
		Terrain3DMeshRenderingQuality terrain3DMeshRenderingQualityByGUID = terrain.GetTerrain3DMeshRenderingQualityByGUID(video.GrassAndTerrain3DMeshRenderingDistance);
		if (terrain3DMeshRenderingQualityByGUID == null)
		{
			return;
		}
		_stopWatch = new DebugStopWatch();
		_stopWatch.Start("UpdateTerrain3DMeshes", "Update", 32, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Terrain\\UpdateTerrain3DMeshes.cs");
		_stopWatch.Start("CreateTerrain3DMeshVisualsForChunk", "Update", 34, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Terrain\\UpdateTerrain3DMeshes.cs");
		_ = TerrainManager.Instance;
		if (instance.TerrainChunkItemsToUpdate.Count == 0)
		{
			foreach (TerrainChunkItem item in TerrainManager.Instance.Chunks.Where((TerrainChunkItem chunkItem) => chunkItem.IsTerrain3dMeshesDirty))
			{
				instance.TerrainChunkItemsToUpdate.Enqueue(item);
			}
		}
		while (instance.TerrainChunkItemsToUpdate.Count > 0)
		{
			TerrainChunkItem terrainChunk = instance.TerrainChunkItemsToUpdate.Dequeue();
			instance.CreateTerrain3DMeshVisualsForChunk(terrainChunk, terrain3DMeshRenderingQualityByGUID);
		}
		_stopWatch.StopOneLevel();
		HybridCamera hybridCamera = PlayerManager.Instance.HybridPlayer1.HybridCamera;
		Vector3 position = hybridCamera.FreeCamera.LookTarget.position;
		Vector3 position2 = hybridCamera.Camera.transform.position;
		_stopWatch.Start("UpdateTerrain3dMeshesVisibility", "Update", 54, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Terrain\\UpdateTerrain3DMeshes.cs");
		Vector2Int a = new Vector2Int((int)position2.x, (int)position2.z);
		Vector2Int b = new Vector2Int((int)instance.LastCameraPosition.x, (int)instance.LastCameraPosition.z);
		int2 heightRange = new int2(terrain.TerrainMinHeight, terrain.TerrainMaxHeight);
		float distance = hybridCamera.FreeCamera.Distance;
		if (Vector2Int.Distance(a, b) > 0.5f || Mathf.Abs(distance - instance.LastCameraZoomLevel) > 0.1f)
		{
			foreach (TerrainChunkItem chunk in TerrainManager.Instance.Chunks)
			{
				instance.UpdateTerrain3dMeshesVisibility(chunk, hybridCamera.Camera, position, terrain3DMeshRenderingQualityByGUID, heightRange);
			}
			instance.LastCameraLookAtPosition = position;
			instance.LastCameraPosition = position2;
			instance.LastCameraZoomLevel = distance;
		}
		else
		{
			foreach (TerrainChunkItem chunk2 in TerrainManager.Instance.Chunks)
			{
				if (chunk2.IsMeshesVisiblityDirty)
				{
					instance.UpdateTerrain3dMeshesVisibility(chunk2, hybridCamera.Camera, position, terrain3DMeshRenderingQualityByGUID, heightRange);
				}
			}
		}
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Render3dMeshes", "Update", 88, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Terrain\\UpdateTerrain3DMeshes.cs");
		instance.Render3dMeshes(hybridCamera.Camera, position);
		_stopWatch.StopOneLevel();
		_stopWatch.StopOneLevel();
	}
}
