using System;
using UnityEngine;

[Serializable]
public class ChangeMeshStateSubRule : ItemStateSubRule
{
	[AssetInspector(AssetType.Mesh)]
	public ulong AssetMesh;

	public bool DoNotRefreshPathfinding;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (!(targetObject == null) && meetsRule)
		{
			ItemMeshReference component = targetObject.GetComponent<ItemMeshReference>();
			bool flag = component.SetMesh(AssetMesh);
			ItemManager.Instance.DirtySizes.Add(component.Item.Root.CubeTransform);
		}
	}
}
