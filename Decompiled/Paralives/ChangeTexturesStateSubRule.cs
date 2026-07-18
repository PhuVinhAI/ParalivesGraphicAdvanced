using System;
using UnityEngine;

[Serializable]
public class ChangeTexturesStateSubRule : ItemStateSubRule
{
	[AssetInspector(AssetType.Texture)]
	public ulong AssetDetailMap;

	[AssetInspector(AssetType.Texture)]
	public ulong AssetDecalMap;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (!(targetObject == null) && meetsRule)
		{
			ItemMeshReference component = targetObject.GetComponent<ItemMeshReference>();
			component.DetailMap = AssetDetailMap;
			component.DecalMap = AssetDecalMap;
			ItemManager.Instance.DirtyMaterials.Add(component);
		}
	}
}
