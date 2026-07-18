using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateChangeTerrainChunkWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetChangeTerrainChunk = Settings.Get<Widgets>().WidgetChangeTerrainChunk;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		HybridReferences instance = HybridReferences.Instance;
		ChangeTerrainChunkWidget changeTerrainChunkWidget = (ChangeTerrainChunkWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetChangeTerrainChunk.GUID);
		bool isVisible = widgetChangeTerrainChunk.IsVisible;
		bool flag = changeTerrainChunkWidget != null;
		if (isVisible)
		{
			if (flag)
			{
				UpdateWidget(player, changeTerrainChunkWidget, hybridPlayer, instance);
			}
			else
			{
				WidgetManager.Instance.CreateWidget<ChangeTerrainChunkWidget>(player.PlayerIndex, widgetChangeTerrainChunk.GUID, "Change Terrain Chunk");
			}
		}
		else if (flag)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetChangeTerrainChunk.GUID);
		}
	}

	private void UpdateWidget(Player player, ChangeTerrainChunkWidget currentWidget, HybridPlayer hybridPlayer, HybridReferences refs)
	{
		if (!currentWidget.IsDirty)
		{
			return;
		}
		TerrainManager instance = TerrainManager.Instance;
		List<int2> surroundingCoords = GetSurroundingCoords();
		List<int2> list = new List<int2>();
		foreach (KeyValuePair<int2, ChangeTerrainChunkWidgetQuad> terrainDebugWidgetQuad in currentWidget.TerrainDebugWidgetQuads)
		{
			if (!surroundingCoords.Contains(terrainDebugWidgetQuad.Key))
			{
				list.Add(terrainDebugWidgetQuad.Key);
			}
		}
		foreach (int2 item in list)
		{
			Object.Destroy(currentWidget.TerrainDebugWidgetQuads[item].gameObject);
			currentWidget.TerrainDebugWidgetQuads.Remove(item);
		}
		foreach (int2 item2 in surroundingCoords)
		{
			if (!currentWidget.TerrainDebugWidgetQuads.ContainsKey(item2))
			{
				ChangeTerrainChunkWidgetQuad changeTerrainChunkWidgetQuad = CreateNewTerrainDebugWidgetQuad(item2, instance.Chunks.HeightMapsPointCount, instance.Chunks.HeightMapsPointSpacing);
				currentWidget.TerrainDebugWidgetQuads.Add(item2, changeTerrainChunkWidgetQuad);
				changeTerrainChunkWidgetQuad.transform.parent = currentWidget.transform;
			}
		}
	}

	private ChangeTerrainChunkWidgetQuad CreateNewTerrainDebugWidgetQuad(int2 quadCoordsToAdd, int2 terrainPointCountPerChunk, float terrainPointSpacing)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = $"TerrainDebugWidgetQuad_{quadCoordsToAdd.x}_{quadCoordsToAdd.y}";
		gameObject.transform.position = new Vector3((float)(quadCoordsToAdd.x * terrainPointCountPerChunk.x) * terrainPointSpacing, 0f, (float)(quadCoordsToAdd.y * terrainPointCountPerChunk.y) * terrainPointSpacing);
		ChangeTerrainChunkWidgetQuad changeTerrainChunkWidgetQuad = gameObject.AddComponent<ChangeTerrainChunkWidgetQuad>();
		changeTerrainChunkWidgetQuad.Coords = quadCoordsToAdd;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		Mesh mesh = new Mesh();
		mesh.vertices = new Vector3[4]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3((float)terrainPointCountPerChunk.x * terrainPointSpacing, 0f, 0f),
			new Vector3(0f, 0f, (float)terrainPointCountPerChunk.y * terrainPointSpacing),
			new Vector3((float)terrainPointCountPerChunk.x * terrainPointSpacing, 0f, (float)terrainPointCountPerChunk.y * terrainPointSpacing)
		};
		mesh.triangles = new int[6] { 0, 2, 1, 1, 2, 3 };
		mesh.RecalculateNormals();
		meshFilter.mesh = mesh;
		Material material = new Material(Shader.Find("Standard"));
		material.color = Color.red;
		meshRenderer.material = material;
		gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
		return changeTerrainChunkWidgetQuad;
	}

	private List<int2> GetSurroundingCoords()
	{
		TerrainManager instance = TerrainManager.Instance;
		List<int2> list = new List<int2>();
		foreach (TerrainChunkItem item in instance.Chunks.GetChunksEnumerator())
		{
			int x = item.AssetData.IndexCoords.x;
			int y = item.AssetData.IndexCoords.y;
			list.AddUnique(new int2(x + 1, y));
			list.AddUnique(new int2(x - 1, y));
			list.AddUnique(new int2(x, y + 1));
			list.AddUnique(new int2(x, y - 1));
		}
		foreach (TerrainChunkItem item2 in instance.Chunks.GetChunksEnumerator())
		{
			int num = list.IndexOf(item2.AssetData.IndexCoords);
			if (num != -1)
			{
				list.RemoveAt(num);
			}
		}
		return list;
	}
}
