using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateDirtyLODGroupsItem : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		BuildModeCatalogTags buildModeCatalogTagsSettings = Settings.Get<BuildModeCatalogTags>();
		Items itemsSettings = Settings.Get<Items>();
		Video video = Settings.Get<Video>();
		Performance performance = Settings.Get<Performance>();
		LODQualityLevel lODQualityLevel = video.LODQualityLevel;
		int num = lODQualityLevel switch
		{
			LODQualityLevel.Low => performance.LODQualities.DistanceOnLow, 
			LODQualityLevel.Medium => performance.LODQualities.DistanceOnMedium, 
			LODQualityLevel.High => performance.LODQualities.DistanceOnHigh, 
			LODQualityLevel.VeryHigh => performance.LODQualities.DistanceOnVeryHigh, 
			_ => -1, 
		};
		foreach (ItemLODGroup dirtyItemLODGroup in instance.DirtyItemLODGroups)
		{
			if (dirtyItemLODGroup.Item == null)
			{
				Debug.LogError($"Dirty dirtyLODGroup {dirtyItemLODGroup} has no item");
				continue;
			}
			if (dirtyItemLODGroup.Item.Root == null)
			{
				Debug.LogError("Dirty dirtyLODGroup " + dirtyItemLODGroup.Item.name + " has no item root", dirtyItemLODGroup.gameObject);
				continue;
			}
			float itemLODBias = GetItemLODBias(dirtyItemLODGroup.Item.Root.CatalogueGUID, lODQualityLevel, itemsSettings, buildModeCatalogTagsSettings);
			float num2 = ((itemLODBias == -1f) ? 1f : (itemLODBias / (float)num));
			LODGroup lodGroup = dirtyItemLODGroup.LodGroup;
			if (dirtyItemLODGroup.Inited)
			{
				LOD[] lODs = lodGroup.GetLODs();
				for (int i = 0; i < lODs.Length; i++)
				{
					lODs[i].screenRelativeTransitionHeight = 1f / (((float)i + 2f) * num2);
				}
				lodGroup.SetLODs(lODs);
				lodGroup.RecalculateBounds();
				continue;
			}
			dirtyItemLODGroup.Inited = true;
			List<LODGroupLevel> lODGroupLevel = dirtyItemLODGroup.LODGroupLevel;
			LOD[] array = new LOD[lODGroupLevel.Count + 1];
			for (int j = 0; j < lODGroupLevel.Count; j++)
			{
				Renderer[] array2 = new Renderer[lODGroupLevel[j].ItemMeshReferences.Count];
				for (int k = 0; k < lODGroupLevel[j].ItemMeshReferences.Count; k++)
				{
					ItemMeshReference targetItemObjectComponent = dirtyItemLODGroup.Item.GetTargetItemObjectComponent<ItemMeshReference>(lODGroupLevel[j].ItemMeshReferences[k], includeSelf: true);
					if (targetItemObjectComponent != null)
					{
						array2[k] = targetItemObjectComponent.MeshRenderer;
					}
				}
				float value = 1f / (((float)j + 2f) * num2);
				value = Mathf.Clamp01(value);
				array[j] = new LOD(value, array2);
			}
			array[lODGroupLevel.Count] = new LOD(Mathf.Clamp01(1f / (((float)lODGroupLevel.Count + 2f) * num2)), null);
			lodGroup.SetLODs(array);
			lodGroup.RecalculateBounds();
		}
		instance.DirtyItemLODGroups.Clear();
	}

	private static float GetItemLODBias(ulong catalogueGUID, LODQualityLevel lodQualityLevel, Items itemsSettings, BuildModeCatalogTags buildModeCatalogTagsSettings)
	{
		return -1f;
	}
}
