using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateSmoothTerrain : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Terrain || player.CurrentTerrainTool != TerrainTools.Height || player.CurrentTerrainHeightTool != TerrainHeightTools.Smooth)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.ButtonConfirm.Down)
		{
			if (InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
			{
				return;
			}
			if (!PlayerManager.Instance.Players[0].IsEditingTown)
			{
				LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(player.PreviousNodeCursotLotGUID);
				if (lotPerimeterZoneObjectByGUID == null)
				{
					return;
				}
				if (player.PreviousNodeCursotLotGUID != player.CurrentTerrainToolZoneGUID)
				{
					player.CurrentTerrainToolZoneGUID = player.PreviousNodeCursotLotGUID;
					player.CurrentTerrainToolZonePoints = ZoneManager.Instance.GetLotPerimeterZonePointsWithoutCurve(lotPerimeterZoneObjectByGUID);
					player.CurrentTerrainToolZoneCheckedPoints.Clear();
				}
			}
			PathfindingManager.Instance.PauseUpdateNavmesh = true;
			player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.Some(TerrainHeightTools.Smooth);
			player.StartedTerrainAction = true;
			Settings.Get<Audio>().BuildMode.AudioSmoothTerrain.Play();
			player.CurrentTerrainElevationChanges.Clear();
		}
		if (hybridPlayer.ButtonConfirm.Pressed && player.StartedTerrainAction)
		{
			TerrainManager instance = TerrainManager.Instance;
			var (flag, center) = instance.GetTerrainCursorHeightMapPosition(player);
			if (flag)
			{
				List<(int2, float)> list = new List<(int2, float)>();
				Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
				float currentTerrainBrushSize = player.CurrentTerrainBrushSize;
				float currentTerrainBrushIntensity = player.CurrentTerrainBrushIntensity;
				foreach (TerrainManager.SetHeightsInCircleHeightFunctionParams item in instance.GetPointsInCircleInHeight(center, (int)currentTerrainBrushSize + 2))
				{
					if (!PlayerManager.Instance.Players[0].IsEditingTown)
					{
						Vector2 vector = new Vector2((float)item.HeightMapPosition.x * instance.Chunks.HeightMapsPointSpacing, (float)item.HeightMapPosition.y * instance.Chunks.HeightMapsPointSpacing);
						if (!player.CurrentTerrainToolZoneCheckedPoints.TryGetValue(vector, out var value))
						{
							value = MathService.PointCollectionContainsPoint(player.CurrentTerrainToolZonePoints, vector);
							player.CurrentTerrainToolZoneCheckedPoints[vector] = value;
						}
						if (!value)
						{
							continue;
						}
					}
					float heightAtHeightMapPosition = instance.GetHeightAtHeightMapPosition(item.HeightMapPosition.x, item.HeightMapPosition.y);
					float num = heightAtHeightMapPosition;
					int num2 = 1;
					TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = instance.Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(item.HeightMapPosition.x + 1, item.HeightMapPosition.y);
					if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem != null)
					{
						num += terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.ComputedHeights[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
						num2++;
					}
					TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition2 = instance.Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(item.HeightMapPosition.x - 1, item.HeightMapPosition.y);
					if (terrainChunkAndLocalCoordAtHeightMapPosition2.ChunkItem != null)
					{
						num += terrainChunkAndLocalCoordAtHeightMapPosition2.ChunkItem.AssetData.ComputedHeights[terrainChunkAndLocalCoordAtHeightMapPosition2.LocalIndex];
						num2++;
					}
					TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition3 = instance.Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(item.HeightMapPosition.x, item.HeightMapPosition.y + 1);
					if (terrainChunkAndLocalCoordAtHeightMapPosition3.ChunkItem != null)
					{
						num += terrainChunkAndLocalCoordAtHeightMapPosition3.ChunkItem.AssetData.ComputedHeights[terrainChunkAndLocalCoordAtHeightMapPosition3.LocalIndex];
						num2++;
					}
					TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition4 = instance.Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(item.HeightMapPosition.x, item.HeightMapPosition.y - 1);
					if (terrainChunkAndLocalCoordAtHeightMapPosition4.ChunkItem != null)
					{
						num += terrainChunkAndLocalCoordAtHeightMapPosition4.ChunkItem.AssetData.ComputedHeights[terrainChunkAndLocalCoordAtHeightMapPosition4.LocalIndex];
						num2++;
					}
					float y = num / (float)num2;
					float s = Time.unscaledDeltaTime * currentTerrainBrushIntensity;
					float num3 = math.lerp(heightAtHeightMapPosition, y, s);
					if (num3 < (float)terrain.TerrainMinHeight)
					{
						num3 = terrain.TerrainMinHeight;
					}
					else if (num3 > (float)terrain.TerrainMaxHeight)
					{
						num3 = terrain.TerrainMaxHeight;
					}
					if (num3 != heightAtHeightMapPosition)
					{
						list.Add((item.HeightMapPosition, num3 - heightAtHeightMapPosition));
					}
				}
				foreach (var (key, num4) in list)
				{
					instance.IncrementHeightAtHeightMapPosition(key.x, key.y, num4);
					if (player.CurrentTerrainElevationChanges.ContainsKey(key))
					{
						player.CurrentTerrainElevationChanges[key] += num4;
					}
					else
					{
						player.CurrentTerrainElevationChanges[key] = num4;
					}
				}
			}
		}
		if (!hybridPlayer.ButtonConfirm.Up || !player.StartedTerrainAction)
		{
			return;
		}
		PathfindingManager.Instance.PauseUpdateNavmesh = false;
		player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.None;
		player.StartedTerrainAction = false;
		int2[] array = new int2[player.CurrentTerrainElevationChanges.Count];
		float[] array2 = new float[player.CurrentTerrainElevationChanges.Count];
		int num5 = 0;
		foreach (KeyValuePair<int2, float> currentTerrainElevationChange in player.CurrentTerrainElevationChanges)
		{
			array[num5] = currentTerrainElevationChange.Key;
			array2[num5] = currentTerrainElevationChange.Value;
			num5++;
		}
		UndoRedoManager.Instance.AddAction(new SculptTerrainAction
		{
			Coords = array,
			Diffs = array2
		}, player.PlayerIndex);
		Settings.Get<Audio>().BuildMode.AudioSmoothTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioSmoothTerrainEnd.Play();
	}
}
