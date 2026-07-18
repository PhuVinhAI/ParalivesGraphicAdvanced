using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using UnityEngine;
using UnityEngine.AI;

public class UpdateNavmeshPreviewWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetNavmeshPreview = Settings.Get<Widgets>().WidgetNavmeshPreview;
		HybridReferences instance = HybridReferences.Instance;
		NavmeshPreviewWidget navmeshPreviewWidget = (NavmeshPreviewWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetNavmeshPreview.GUID);
		bool isVisible = widgetNavmeshPreview.IsVisible;
		bool flag = navmeshPreviewWidget != null;
		if (isVisible)
		{
			if (flag)
			{
				UpdateWidget(navmeshPreviewWidget, instance);
			}
			else
			{
				WidgetManager.Instance.CreateWidget<NavmeshPreviewWidget>(player.PlayerIndex, widgetNavmeshPreview.GUID, "Navmesh Preview");
			}
		}
		else if (flag)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetNavmeshPreview.GUID);
		}
	}

	private void UpdateWidget(NavmeshPreviewWidget currentWidget, HybridReferences refs)
	{
		if (PathfindingManager.Instance.CurrentNavMeshState != PathfindingManager.NavMeshState.Idle)
		{
			currentWidget.IsDirty = true;
		}
		else if (currentWidget.IsDirty)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			CreateSurfaceRenderers(currentWidget, refs);
			CreateLinkRenderers(currentWidget, refs);
			currentWidget.IsDirty = false;
			stopwatch.Stop();
		}
	}

	private void CreateLinkRenderers(NavmeshPreviewWidget currentWidget, HybridReferences refs)
	{
		foreach (LineRenderer lineRenderer2 in currentWidget.LineRenderers)
		{
			Object.Destroy(lineRenderer2.gameObject);
		}
		currentWidget.LineRenderers.Clear();
		foreach (PathLink item in PathfindingManager.Instance.NavMeshLinkList.GetEnumerator())
		{
			GameObject gameObject = new GameObject("Link");
			gameObject.transform.SetParent(currentWidget.transform);
			LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
			currentWidget.LineRenderers.Add(lineRenderer);
			lineRenderer.material = refs.SegmentPreviewMaterial;
			lineRenderer.startWidth = 0.07f;
			lineRenderer.endWidth = 0.07f;
			lineRenderer.startColor = Color.blue;
			lineRenderer.endColor = Color.blue;
			lineRenderer.positionCount = 4;
			Vector3 vector = item.Link.transform.position + item.Link.transform.rotation * item.Link.startPoint;
			Vector3 vector2 = item.Link.transform.position + item.Link.transform.rotation * item.Link.endPoint;
			lineRenderer.SetPosition(0, vector);
			lineRenderer.SetPosition(1, vector + Vector3.up * 0.3f);
			lineRenderer.SetPosition(2, vector2 + Vector3.up * 0.3f);
			lineRenderer.SetPosition(3, vector2);
		}
	}

	private void CreateSurfaceRenderersPerTriangles(NavmeshPreviewWidget currentWidget, HybridReferences refs)
	{
		foreach (MeshRenderer surfaceRenderer in currentWidget.SurfaceRenderers)
		{
			Object.Destroy(surfaceRenderer.material);
			Object.Destroy(surfaceRenderer.gameObject);
		}
		currentWidget.SurfaceRenderers.Clear();
		NavMeshTriangulation navMeshTriangulation = NavMesh.CalculateTriangulation();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < navMeshTriangulation.areas.Length; i++)
		{
			if (!dictionary.ContainsKey(navMeshTriangulation.areas[i]))
			{
				dictionary[navMeshTriangulation.areas[i]] = new List<int>();
			}
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i]);
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i + 1]);
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i + 2]);
		}
		Material source = CreateMaterial();
		foreach (KeyValuePair<int, List<int>> item in dictionary)
		{
			List<int> value = item.Value;
			for (int j = 0; j < value.Count; j += 3)
			{
				Vector3[] array = new Vector3[3];
				int[] triangles = new int[3] { 0, 1, 2 };
				array[0] = navMeshTriangulation.vertices[value[j]];
				array[1] = navMeshTriangulation.vertices[value[j + 1]];
				array[2] = navMeshTriangulation.vertices[value[j + 2]];
				MeshRenderer meshRenderer = new GameObject("Surface").AddComponent<MeshRenderer>();
				Material material = new Material(source);
				Color color = RandomColor();
				color.a = 0.5f;
				material.color = color;
				meshRenderer.material = material;
				MeshFilter meshFilter = meshRenderer.gameObject.AddComponent<MeshFilter>();
				Mesh mesh = new Mesh();
				mesh.SetVertices(array);
				mesh.SetTriangles(triangles, 0);
				meshFilter.mesh = mesh;
				meshRenderer.transform.SetParent(currentWidget.transform);
				currentWidget.SurfaceRenderers.Add(meshRenderer);
			}
		}
	}

	public Color RandomColor()
	{
		return Color.HSVToRGB(Random.value, 1f, 1f);
	}

	public Material CreateMaterial()
	{
		Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		material.SetInt("_ZWrite", 0);
		material.SetInt("_Surface", 1);
		Color white = Color.white;
		white.a = 0.5f;
		material.color = white;
		material.renderQueue = 3000;
		material.SetShaderPassEnabled("ShadowCaster", enabled: false);
		material.SetShaderPassEnabled("DepthOnly", enabled: false);
		material.SetOverrideTag("RenderType", "Transparent");
		material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
		return material;
	}

	private void CreateSurfaceRenderers(NavmeshPreviewWidget currentWidget, HybridReferences refs)
	{
		NavMeshTriangulation navMeshTriangulation = NavMesh.CalculateTriangulation();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < navMeshTriangulation.areas.Length; i++)
		{
			if (!dictionary.ContainsKey(navMeshTriangulation.areas[i]))
			{
				dictionary[navMeshTriangulation.areas[i]] = new List<int>();
			}
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i]);
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i + 1]);
			dictionary[navMeshTriangulation.areas[i]].Add(navMeshTriangulation.indices[3 * i + 2]);
		}
		currentWidget.transform.position = new Vector3(0f, 0.01f, 0f);
		MeshRenderer meshRenderer = currentWidget.MeshRenderer;
		meshRenderer.material = refs.SegmentPreviewMaterial;
		MeshFilter meshFilter = currentWidget.MeshFilter;
		Mesh mesh = new Mesh();
		mesh.subMeshCount = dictionary.Count;
		Material[] array = new Material[dictionary.Count];
		int num = 0;
		foreach (KeyValuePair<int, List<int>> item in dictionary)
		{
			mesh.SetVertices(navMeshTriangulation.vertices);
			mesh.SetTriangles(item.Value, num);
			Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 10);
			material.SetInt("_ZWrite", 0);
			material.SetInt("_Surface", 1);
			Color color = Color.white;
			if (item.Key == 3)
			{
				color = new Color(0.49803922f, 0.2509804f, 0.49803922f, 0.5f);
			}
			else if (item.Key == 4)
			{
				color = new Color(0.2509804f, 0.49803922f, 0.2509804f, 0.5f);
			}
			color.a = 0.5f;
			material.color = color;
			material.renderQueue = 3000;
			material.SetShaderPassEnabled("ShadowCaster", enabled: false);
			material.SetShaderPassEnabled("DepthOnly", enabled: false);
			material.SetOverrideTag("RenderType", "Transparent");
			material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
			array[num] = material;
			num++;
		}
		meshFilter.mesh = mesh;
		meshRenderer.materials = array;
	}

	private (List<Vector3> vertices, List<int> triangles) GetVerticesAndTriangles(NavMeshTriangulation triangulation, List<int> triangleIndexes)
	{
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		foreach (int triangleIndex in triangleIndexes)
		{
			Vector3 item = triangulation.vertices[triangleIndex];
			int num = list.IndexOf(item);
			if (num == -1)
			{
				list2.Add(list.Count);
				list.Add(item);
			}
			else
			{
				list2.Add(num);
			}
		}
		return (vertices: list, triangles: list2);
	}
}
