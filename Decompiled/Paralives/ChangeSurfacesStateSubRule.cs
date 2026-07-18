using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChangeSurfacesStateSubRule : ItemStateSubRule
{
	public List<ChangeSurfaceData> Surfaces = new List<ChangeSurfaceData>();

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null || !meetsRule)
		{
			return;
		}
		ItemMeshReference component = targetObject.GetComponent<ItemMeshReference>();
		foreach (ChangeSurfaceData surface in Surfaces)
		{
			if (surface.Index < component.Surfaces.Count)
			{
				component.Surfaces[surface.Index] = surface.Surface;
			}
		}
		ItemManager.Instance.DirtyMaterials.Add(component);
	}
}
