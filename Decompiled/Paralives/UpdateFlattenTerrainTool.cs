using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateFlattenTerrainTool : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Terrain || player.CurrentTerrainTool != TerrainTools.Height || player.CurrentTerrainHeightTool != TerrainHeightTools.Flatten)
		{
			return;
		}
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		TerrainManager instance = TerrainManager.Instance;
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
			player.StartedTerrainAction = true;
			player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.Some(TerrainHeightTools.Flatten);
			Settings.Get<Audio>().BuildMode.AudioFlattenTerrain.Play();
			player.CurrentTerrainElevationChanges.Clear();
			PathfindingManager.Instance.PauseUpdateNavmesh = true;
			int2 item = instance.GetTerrainCursorHeightMapPosition(player).position;
			if (player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Floor)
			{
				player.CurrentTerrainTargetHeight = player.RaycastGameObject.transform.position.y;
			}
			else
			{
				player.CurrentTerrainTargetHeight = instance.GetHeightAtHeightMapPosition(item.x, item.y);
			}
		}
		if (hybridPlayer.ButtonConfirm.Pressed && player.StartedTerrainAction)
		{
			var (flag, center) = instance.GetTerrainCursorHeightMapPosition(player);
			if (flag)
			{
				List<(int2, float)> list = new List<(int2, float)>();
				float currentTerrainBrushSize = player.CurrentTerrainBrushSize;
				float currentTerrainBrushIntensity = player.CurrentTerrainBrushIntensity;
				foreach (TerrainManager.SetHeightsInCircleHeightFunctionParams item2 in instance.GetPointsInCircleInHeight(center, (int)currentTerrainBrushSize + 2))
				{
					if (!PlayerManager.Instance.Players[0].IsEditingTown)
					{
						Vector2 vector = new Vector2((float)item2.HeightMapPosition.x * instance.Chunks.HeightMapsPointSpacing, (float)item2.HeightMapPosition.y * instance.Chunks.HeightMapsPointSpacing);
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
					float num = item2.ChunkItemAndLocalCoord.ChunkItem.AssetData.ComputedHeights[item2.ChunkItemAndLocalCoord.LocalIndex];
					float s = Time.unscaledDeltaTime * currentTerrainBrushIntensity * terrain.BrushCurve.Evaluate(item2.DistanceRatio);
					float num2 = math.lerp(num, player.CurrentTerrainTargetHeight, s);
					if (num2 < (float)terrain.TerrainMinHeight)
					{
						num2 = terrain.TerrainMinHeight;
					}
					else if (num2 > (float)terrain.TerrainMaxHeight)
					{
						num2 = terrain.TerrainMaxHeight;
					}
					if (num2 != num)
					{
						list.Add((item2.HeightMapPosition, num2 - num));
					}
				}
				foreach (var (key, num3) in list)
				{
					instance.IncrementHeightAtHeightMapPosition(key.x, key.y, num3);
					if (player.CurrentTerrainElevationChanges.ContainsKey(key))
					{
						player.CurrentTerrainElevationChanges[key] += num3;
					}
					else
					{
						player.CurrentTerrainElevationChanges[key] = num3;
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
		int num4 = 0;
		foreach (KeyValuePair<int2, float> currentTerrainElevationChange in player.CurrentTerrainElevationChanges)
		{
			array[num4] = currentTerrainElevationChange.Key;
			array2[num4] = currentTerrainElevationChange.Value;
			num4++;
		}
		UndoRedoManager.Instance.AddAction(new SculptTerrainAction
		{
			Coords = array,
			Diffs = array2
		}, player.PlayerIndex);
		Settings.Get<Audio>().BuildMode.AudioFlattenTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioFlattenTerrainEnd.Play();
	}
}
