using System;
using Setting;
using UnityEngine;

public class UpdateTerrainCursor : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetTerrainCursor = Settings.Get<Widgets>().WidgetTerrainCursor;
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		if (player.State == GameStates.Terrain)
		{
			TerrainManager instance = TerrainManager.Instance;
			WidgetVisual widgetVisual = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetTerrainCursor.GUID);
			if (widgetVisual == null)
			{
				WidgetVisualData widgetVisualData = widgetTerrainCursor.WidgetVisuals[0];
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				Material material = new Material(HybridReferences.Instance.TerrainCursorMaterial);
				material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
				material.color = widgetVisualData.Color;
				widgetVisual = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetTerrainCursor.GUID, "TerrainCursor");
				widgetVisual.Transform.eulerAngles = widgetVisualData.RotationEuler;
				widgetVisual.Transform.localScale = Vector3.zero;
				widgetVisual.MeshRenderer.material = material;
				widgetVisual.MeshFilter.mesh = mesh;
			}
			float currentToolCursorFactor = GetCurrentToolCursorFactor(player, instance);
			float num = (2f * player.CurrentTerrainBrushSize + (float)terrain.SplatBrushSoftnessBorderSize) * currentToolCursorFactor;
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			Vector3 vector = (CursorManager.Instance.MouseLockedInPlace ? ((Vector3)CursorManager.Instance.MouseLockedPosition) : Input.mousePosition);
			Ray ray = hybridPlayer.HybridCamera.Camera.ScreenPointToRay(vector);
			(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.CastAndGoThroughTerrainHoles(ray.origin, ray.direction, 1000f, includeTerrain: true, includeFloor: true, includeWalls: false, includeObjects: false);
			RaycastHit item = tuple.hit;
			ColliderType item2 = tuple.type;
			Vector3 vector2 = item.point;
			if (item2 == ColliderType.None)
			{
				vector2 = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, vector, new Vector3(0f, player.PreviousValidTerrainCursorPosition.y, 0f), 0uL);
			}
			widgetVisual.transform.localPosition = vector2;
			widgetVisual.transform.localScale = new Vector3(num, num, 50f);
			player.PreviousValidTerrainCursorPosition = vector2;
			if (PlayerManager.Instance.Players[0].IsEditingTown)
			{
				widgetVisual.ChangeVisibility(show: true);
				return;
			}
			(bool, ulong) nodeCursorLotPerimeterOfHousehold = ZoneManager.Instance.GetNodeCursorLotPerimeterOfHousehold(vector2, player.PreviousNodeCursotLotGUID);
			bool item3 = nodeCursorLotPerimeterOfHousehold.Item1;
			ulong item4 = nodeCursorLotPerimeterOfHousehold.Item2;
			player.PreviousNodeCursotLotGUID = item4;
			widgetVisual.ChangeVisibility(item3);
		}
		else
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetTerrainCursor.GUID);
		}
	}

	private float GetCurrentToolCursorFactor(Player player, TerrainManager terrainManager)
	{
		return player.CurrentTerrainTool switch
		{
			TerrainTools.Height => terrainManager.Chunks.HeightMapsPointSpacing, 
			TerrainTools.Terrain3DMesh => terrainManager.Chunks.SplatMapToHeightMapFactor, 
			TerrainTools.Water => 1f, 
			_ => throw new NotImplementedException(), 
		};
	}
}
