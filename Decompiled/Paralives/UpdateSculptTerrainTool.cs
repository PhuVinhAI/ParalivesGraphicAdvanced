using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateSculptTerrainTool : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		bool flag = player.State == GameStates.Terrain && player.CurrentTerrainTool == TerrainTools.Height;
		Shader.SetGlobalFloat("_HasTerrainTopologyLines", flag ? 1f : 0f);
		if (!flag || (player.CurrentTerrainHeightTool != TerrainHeightTools.Elevate && player.CurrentTerrainHeightTool != TerrainHeightTools.Lower))
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player);
		bool flag2 = (player.CurrentTerrainHeightTool == TerrainHeightTools.Elevate && !InputManager.ControlOrCommand) || (player.CurrentTerrainHeightTool == TerrainHeightTools.Lower && InputManager.ControlOrCommand);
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
			player.StartedTerrainAction = true;
			player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.Some(player.CurrentTerrainHeightTool);
			if (flag2)
			{
				Settings.Get<Audio>().BuildMode.AudioRaiseTerrain.Play();
			}
			else
			{
				Settings.Get<Audio>().BuildMode.AudioLowerTerrain.Play();
			}
			player.CurrentTerrainElevationChanges.Clear();
		}
		if (hybridPlayer.ButtonConfirm.Pressed && player.StartedTerrainAction)
		{
			TerrainManager instance = TerrainManager.Instance;
			var (flag3, center) = instance.GetTerrainCursorHeightMapPosition(player);
			if (flag3)
			{
				Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
				float currentTerrainBrushSize = player.CurrentTerrainBrushSize;
				float currentTerrainBrushIntensity = player.CurrentTerrainBrushIntensity;
				float num = (flag2 ? 1f : (-1f));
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
					float num2 = Time.unscaledDeltaTime * num * currentTerrainBrushIntensity * terrain.BrushCurve.Evaluate(item.DistanceRatio);
					float num3 = heightAtHeightMapPosition + num2;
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
						instance.SetHeightAtHeightMapPosition(item.HeightMapPosition.x, item.HeightMapPosition.y, num3);
						if (!player.CurrentTerrainElevationChanges.ContainsKey(item.HeightMapPosition))
						{
							player.CurrentTerrainElevationChanges[item.HeightMapPosition] = num2;
						}
						else
						{
							player.CurrentTerrainElevationChanges[item.HeightMapPosition] += num3 - heightAtHeightMapPosition;
						}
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
		Settings.Get<Audio>().BuildMode.AudioRaiseTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioLowerTerrain.Stop();
		if (flag2)
		{
			Settings.Get<Audio>().BuildMode.AudioRaiseTerrainEnd.Play();
		}
		else
		{
			Settings.Get<Audio>().BuildMode.AudioLowerTerrainEnd.Play();
		}
	}
}
