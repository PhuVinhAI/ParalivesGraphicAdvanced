using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateTerrainMaterialTool : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Terrain || player.CurrentTerrainTool != TerrainTools.Terrain3DMesh)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player);
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		Terrain3DMeshItem terrain3DMeshByGUID = terrain.GetTerrain3DMeshByGUID(player.SelectedTerrain3dMeshGUID);
		if (terrain3DMeshByGUID == null)
		{
			return;
		}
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
			player.LastFrameWasUsingTerrainMaterialTool = true;
			player.CurrentTerrainMaterialChanges.Clear();
			player.CurrentTerrainSplatChanges.Clear();
			player.PreviousTerrainCursorPosition = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetTerrainCursor.GUID).Transform.position;
			player.PreviousTerrainCursorPosition.y = 0f;
			terrain3DMeshByGUID.AudioWhilePainting.Play();
		}
		if (!player.LastFrameWasUsingTerrainMaterialTool)
		{
			return;
		}
		if (hybridPlayer.ButtonConfirm.Pressed)
		{
			TerrainManager instance = TerrainManager.Instance;
			Vector3 position = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetTerrainCursor.GUID).Transform.position;
			position.y = 0f;
			int2 int5 = instance.Chunks.WorldPositionToHeightMapPosition(position);
			float num = player.CurrentTerrainBrushSize + (float)terrain.SplatBrushSoftnessBorderSize / 2f;
			num *= (float)instance.Chunks.HeightMapsPointCount / (float)instance.Chunks.SplatMapPixels;
			float num2 = math.distance(player.PreviousTerrainCursorPosition, position);
			float b = num / 3f;
			b = Mathf.Max(0.2f, b);
			if (num2 < b)
			{
				BoundInt2D bound = new BoundInt2D(int5, int5).Grow((int)num);
				bound = instance.Chunks.HeightMapPointsBound.Intersect(bound);
				DrawMaterial(player, terrain3DMeshByGUID, instance, int5, num, bound, terrain);
			}
			else
			{
				Vector3 normalized = (position - player.PreviousTerrainCursorPosition).normalized;
				int num3 = Mathf.CeilToInt(num2);
				float t = (player.CurrentTerrainBrushSize - terrain.MinMaterialBrushRadius) / terrain.MaxMaterialBrushRadius;
				float b2 = Mathf.Lerp(terrain.Terrain3DMeshDrawLineMinStep, terrain.Terrain3DMeshDrawLineMaxStep, t);
				b2 = Mathf.Max(0.1f, b2);
				for (float num4 = 0f; num4 < (float)num3; num4 += b2)
				{
					Vector3 worldPosition = player.PreviousTerrainCursorPosition + normalized * num4;
					int2 int6 = instance.Chunks.WorldPositionToHeightMapPosition(worldPosition);
					BoundInt2D bound2 = new BoundInt2D(int6, int6).Grow((int)num);
					bound2 = instance.Chunks.HeightMapPointsBound.Intersect(bound2);
					DrawMaterial(player, terrain3DMeshByGUID, instance, int6, num, bound2, terrain);
				}
			}
			int2 int7 = instance.Chunks.WorldPositionToSplatMapPosition(position);
			int num5 = (int)player.CurrentTerrainBrushSize;
			float num6 = math.distance(player.PreviousTerrainCursorPosition, position);
			float b3 = (float)num5 / 3f;
			b3 = Mathf.Max(0.2f, b3);
			if (num6 < b3)
			{
				new Stopwatch().Start();
				BoundInt2D bound3 = new BoundInt2D(int7, int7).Grow(num5 + terrain.SplatBrushSoftnessBorderSize);
				bound3 = instance.Chunks.SplatMapPointsBound.Intersect(bound3);
				PaintSplatMap(player, int7, num5, bound3, terrain.SplatBrushSoftnessBorderSize, terrain3DMeshByGUID);
			}
			else
			{
				Vector3 normalized2 = (position - player.PreviousTerrainCursorPosition).normalized;
				int num7 = Mathf.CeilToInt(num6);
				float t2 = (player.CurrentTerrainBrushSize - terrain.MinMaterialBrushRadius) / terrain.MaxMaterialBrushRadius;
				float b4 = Mathf.Lerp(terrain.SplatMapDrawLineMinStep, terrain.SplatMapDrawLineMaxStep, t2);
				b4 = Mathf.Max(0.1f, b4);
				new Stopwatch().Start();
				for (float num8 = 0f; num8 < (float)num7; num8 += b4)
				{
					Vector3 worldPosition2 = player.PreviousTerrainCursorPosition + normalized2 * num8;
					int2 int8 = instance.Chunks.WorldPositionToSplatMapPosition(worldPosition2);
					BoundInt2D bound4 = new BoundInt2D(int8, int8).Grow(num5 + terrain.SplatBrushSoftnessBorderSize);
					bound4 = instance.Chunks.SplatMapPointsBound.Intersect(bound4);
					PaintSplatMap(player, int8, num5, bound4, terrain.SplatBrushSoftnessBorderSize, terrain3DMeshByGUID);
				}
			}
			player.PreviousTerrainCursorPosition = position;
		}
		if (!hybridPlayer.ButtonConfirm.Up)
		{
			return;
		}
		PathfindingManager.Instance.PauseUpdateNavmesh = false;
		player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.None;
		player.LastFrameWasUsingTerrainMaterialTool = false;
		int2[] array = new int2[player.CurrentTerrainMaterialChanges.Count];
		(int, int)[] array2 = new(int, int)[player.CurrentTerrainMaterialChanges.Count];
		int num9 = 0;
		foreach (KeyValuePair<int2, (int, int)> currentTerrainMaterialChange in player.CurrentTerrainMaterialChanges)
		{
			array[num9] = currentTerrainMaterialChange.Key;
			array2[num9] = (currentTerrainMaterialChange.Value.Item1, currentTerrainMaterialChange.Value.Item2);
			num9++;
		}
		int2[] array3 = new int2[player.CurrentTerrainSplatChanges.Count];
		(float[], float[])[] array4 = new(float[], float[])[player.CurrentTerrainSplatChanges.Count];
		num9 = 0;
		foreach (KeyValuePair<int2, (float[], float[])> currentTerrainSplatChange in player.CurrentTerrainSplatChanges)
		{
			array3[num9] = currentTerrainSplatChange.Key;
			array4[num9] = (currentTerrainSplatChange.Value.Item1, currentTerrainSplatChange.Value.Item2);
			num9++;
		}
		int actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		UndoRedoManager.Instance.AddAction(new SetSplatMapAction
		{
			Coords = array3,
			BeforeAndAfters = array4,
			ActionID = actionID
		}, player.PlayerIndex);
		UndoRedoManager.Instance.AddAction(new SetTerrainMaterialAction
		{
			Coords = array,
			BeforeAndAfters = array2,
			ActionID = actionID
		}, player.PlayerIndex);
		terrain3DMeshByGUID.AudioWhilePainting.Stop();
		terrain3DMeshByGUID.AudioEndPainting.Play();
	}

	private static void DrawMaterial(Player player, Terrain3DMeshItem terrainPaint, TerrainManager terrainManager, int2 closestCursorCoord, float brushRadius, BoundInt2D drawBounds, Setting.Terrain terrainSettings)
	{
		float num = brushRadius - (float)terrainSettings.SplatBrushSoftnessBorderSize * terrainManager.Chunks.SplatMapToHeightMapFactor;
		for (int i = drawBounds.Left; i <= drawBounds.Right; i++)
		{
			for (int j = drawBounds.Bottom; j <= drawBounds.Top; j++)
			{
				int2 int5 = new int2(i, j);
				float num2 = math.distance(closestCursorCoord, int5);
				if (num2 > brushRadius)
				{
					continue;
				}
				int terrainMaterialtAt = terrainManager.GetTerrainMaterialtAt(i, j);
				if (terrainMaterialtAt == terrainPaint.UniqueByteIdentifier)
				{
					continue;
				}
				if (!PlayerManager.Instance.Players[0].IsEditingTown)
				{
					Vector2 vector = new Vector2((float)i * terrainManager.Chunks.HeightMapsPointSpacing, (float)j * terrainManager.Chunks.HeightMapsPointSpacing);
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
				if (!player.CurrentTerrainMaterialChanges.ContainsKey(int5))
				{
					player.CurrentTerrainMaterialChanges[int5] = (terrainMaterialtAt, terrainMaterialtAt);
				}
				Terrain3DMeshItem terrain3DMeshByGUID = terrainSettings.GetTerrain3DMeshByGUID((byte)terrainMaterialtAt);
				bool isOnBrushBorder = num2 >= num;
				if (ShouldChangeMaterial(terrain3DMeshByGUID.IsTallMesh, terrainPaint.IsTallMesh, isOnBrushBorder))
				{
					terrainManager.SetTerrainMaterialAt(i, j, terrainPaint.UniqueByteIdentifier);
					player.CurrentTerrainMaterialChanges[int5] = (player.CurrentTerrainMaterialChanges[int5].Item1, terrainPaint.UniqueByteIdentifier);
				}
			}
		}
	}

	private static bool ShouldChangeMaterial(bool currentlyIsTallMesh, bool newMaterialIsTallMesh, bool isOnBrushBorder)
	{
		if (!currentlyIsTallMesh)
		{
			if (!newMaterialIsTallMesh)
			{
				return true;
			}
			return true;
		}
		if (!newMaterialIsTallMesh)
		{
			return !isOnBrushBorder;
		}
		return true;
	}

	private static void PaintSplatMap(Player player, int2 center, int centerRadius, BoundInt2D drawBounds, int splatBrushSoftnessBorderSize, Terrain3DMeshItem terrainPaint)
	{
		int splatBrushEraseOverBorderOffset = Settings.Get<Setting.Terrain>().SplatBrushEraseOverBorderOffset;
		TerrainManager instance = TerrainManager.Instance;
		for (int i = drawBounds.Left; i <= drawBounds.Right; i++)
		{
			for (int j = drawBounds.Bottom; j <= drawBounds.Top; j++)
			{
				int2 int5 = new int2(i, j);
				float num = math.distance(center, int5);
				if (num > (float)(centerRadius + splatBrushSoftnessBorderSize))
				{
					continue;
				}
				if (!PlayerManager.Instance.Players[0].IsEditingTown)
				{
					Vector2 vector = new Vector2((float)i * instance.Chunks.SplatMapToHeightMapFactor, (float)j * instance.Chunks.SplatMapToHeightMapFactor);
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
				float[] splatMapPixels = instance.GetSplatMapPixels(i, j);
				if (!player.CurrentTerrainSplatChanges.ContainsKey(int5))
				{
					player.CurrentTerrainSplatChanges[int5] = (splatMapPixels, splatMapPixels);
				}
				var (num2, eraceBorder) = CalculatePaintValues(centerRadius, splatBrushSoftnessBorderSize, num, splatBrushEraseOverBorderOffset);
				instance.SetTerrainPaintPixel(i, j, num2, eraceBorder, terrainPaint.TerrainTextureIndex);
				instance.SetTerrainTallMeshPixel(i, j, num2, terrainPaint.IsTallMesh);
				float[] splatMapPixels2 = instance.GetSplatMapPixels(i, j);
				player.CurrentTerrainSplatChanges[int5] = (player.CurrentTerrainSplatChanges[int5].Item1, splatMapPixels2);
			}
		}
	}

	public static (float paintValue, float maxValueOver) CalculatePaintValues(int centerRadius, int splatBrushSoftnessBorderSize, float distance, float overRemoveBorderOffset)
	{
		float item = 1f;
		if (distance >= (float)centerRadius)
		{
			item = 1f - (distance - (float)centerRadius + 1f) / (float)(splatBrushSoftnessBorderSize + 1);
		}
		float item2 = 0f;
		if (distance >= (float)centerRadius - overRemoveBorderOffset + (float)splatBrushSoftnessBorderSize)
		{
			item2 = 1f;
		}
		else if (distance >= (float)centerRadius - overRemoveBorderOffset)
		{
			item2 = (distance - (float)centerRadius + overRemoveBorderOffset) / (float)splatBrushSoftnessBorderSize;
		}
		return (paintValue: item, maxValueOver: item2);
	}
}
