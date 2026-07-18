using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class MoldingManager
{
	private static MoldingManager _instance;

	public List<MoldingObject> AllMoldings = new List<MoldingObject>();

	public List<MoldingObject> DirtyMaterials = new List<MoldingObject>();

	public static MoldingManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MoldingManager();
			}
			return _instance;
		}
	}

	public void DestroyMolding(MoldingObject molding)
	{
		if (molding == null || molding.gameObject == null)
		{
			return;
		}
		AllMoldings.Remove(molding);
		foreach (MoldingObjectRenderer visual in molding.Visuals)
		{
			DestroyMoldingVisual(visual);
		}
		Object.Destroy(molding.gameObject);
	}

	public void DestroyMoldingVisual(MoldingObjectRenderer visual)
	{
		Object.Destroy(visual.MeshFilter.mesh);
		Object.Destroy(visual.MeshCollider.sharedMesh);
	}

	public MoldingObject CreateMolding(SegmentWallSectionObject wallSection, MoldingData data)
	{
		GameObject gameObject = new GameObject("Molding");
		gameObject.transform.SetParent(wallSection.transform);
		gameObject.transform.localPosition = Vector3.zero;
		MoldingObject moldingObject = gameObject.AddComponent<MoldingObject>();
		moldingObject.WallSection = wallSection;
		moldingObject.Data = data;
		wallSection.Moldings.Add(moldingObject);
		AllMoldings.Add(moldingObject);
		return moldingObject;
	}

	public MoldingObjectRenderer CreateMoldingVisual(MoldingObject moldingObject, Vector3 position, Quaternion rotation, Vector3 scale, Mesh mesh, MoldingElement moldingData)
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		GameObject gameObject = new GameObject("MoldingVisual");
		MoldingObjectRenderer moldingObjectRenderer = gameObject.AddComponent<MoldingObjectRenderer>();
		moldingObjectRenderer.Initialize();
		moldingObjectRenderer.transform.SetParent(moldingObject.transform);
		moldingObjectRenderer.Molding = moldingObject;
		moldingObjectRenderer.transform.localPosition = position;
		moldingObjectRenderer.transform.rotation = rotation;
		moldingObjectRenderer.transform.localScale = scale;
		CreateOrUpdateMoldingMaterial(moldingObjectRenderer.MeshRenderer, moldingData.Surfaces, moldingObject.Data.Colors, moldingData.ColorZoneMap, Settings.Get<Surfaces>());
		moldingObjectRenderer.MeshRenderer.receiveShadows = true;
		moldingObjectRenderer.MeshRenderer.enabled = moldingObject.WallSection.SideA.MeshRenderer.enabled;
		moldingObjectRenderer.MeshRenderer.shadowCastingMode = moldingObject.WallSection.SideA.MeshRenderer.shadowCastingMode;
		moldingObjectRenderer.MeshFilter.mesh = mesh;
		moldingObjectRenderer.MeshCollider.sharedMesh = mesh;
		gameObject.layer = (moldingObjectRenderer.MeshRenderer.enabled ? gameObjects.Wall : gameObjects.WallInvisible);
		RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
		raycastTarget.ColliderType = ColliderType.Molding;
		raycastTarget.RaycastObject = moldingObject.gameObject;
		return moldingObjectRenderer;
	}

	public MoldingObjectRenderer CreateMoldingVisualForCustomMesh(MoldingObject moldingObject, Mesh mesh, MoldingElement moldingData)
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		GameObject gameObject = new GameObject("MoldingVisual");
		MoldingObjectRenderer moldingObjectRenderer = gameObject.AddComponent<MoldingObjectRenderer>();
		moldingObjectRenderer.Initialize();
		moldingObjectRenderer.transform.SetParent(moldingObject.transform);
		moldingObjectRenderer.transform.localPosition = Vector3.zero;
		moldingObjectRenderer.Molding = moldingObject;
		CreateOrUpdateMoldingMaterial(moldingObjectRenderer.MeshRenderer, moldingData.Surfaces, moldingObject.Data.Colors, moldingData.ColorZoneMap, Settings.Get<Surfaces>());
		moldingObjectRenderer.MeshRenderer.receiveShadows = true;
		moldingObjectRenderer.MeshRenderer.enabled = moldingObject.WallSection.SideA.MeshRenderer.enabled;
		moldingObjectRenderer.MeshRenderer.shadowCastingMode = moldingObject.WallSection.SideA.MeshRenderer.shadowCastingMode;
		moldingObjectRenderer.MeshFilter.mesh = mesh;
		moldingObjectRenderer.MeshCollider.sharedMesh = mesh;
		gameObject.layer = (moldingObjectRenderer.MeshRenderer.enabled ? gameObjects.Wall : gameObjects.WallInvisible);
		RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
		raycastTarget.ColliderType = ColliderType.Molding;
		raycastTarget.RaycastObject = moldingObject.gameObject;
		return moldingObjectRenderer;
	}

	public void CreateOrUpdateMoldingMaterial(MeshRenderer renderer, UlongAndGuid[] surfaces, Color[] colors, ulong colorZoneMap, Surfaces surfaceSetting, bool isHovered = false, bool bulldozeHover = false)
	{
		if (colors == null)
		{
			colors = SwatchManager.Instance.GetNullColors();
		}
		MaterialBuilder materialBuilder = MaterialBuilder.Init().WithSurfaces(surfaces.GetEnumerable().ToList()).IsSelected(value: false)
			.IsHovered(isHovered)
			.IsFlashingRed(bulldozeHover);
		bool withBatching = !isHovered && !bulldozeHover && surfaceSetting.EnableMaterialBatching;
		Material material = ((colorZoneMap != 0L) ? materialBuilder.WithColorZoneDefinition(ZoneDefinition.ColorZoneMapNew).WithColorZoneMap(colorZoneMap).WithColors(colors)
			.UpdateMaterial(renderer) : ((colors.Length <= 1) ? materialBuilder.WithColorZoneDefinition(ZoneDefinition.OneZoneNew).WithColor(colors[0]).UpdateMaterial(renderer, withBatching) : materialBuilder.WithColorZoneDefinition(ZoneDefinition.VertexZones).WithColors(colors).UpdateMaterial(renderer, withBatching)));
		renderer.material = material;
	}
}
