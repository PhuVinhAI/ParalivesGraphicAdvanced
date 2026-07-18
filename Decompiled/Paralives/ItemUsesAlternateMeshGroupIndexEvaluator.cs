using Setting;

public class ItemUsesAlternateMeshGroupIndexEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		if (itemByGUID == null)
		{
			return false;
		}
		foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
		{
			int meshIndex = child.MeshIndex;
			if (meshIndex != requirement.MeshIndex)
			{
				continue;
			}
			CatalogueItemMeshPart partForIndex = itemByGUID.GetPartForIndex(meshIndex);
			if (partForIndex == null)
			{
				return requirement.AllowIfNoAlternateMesh;
			}
			AlternateMeshGroup groupByGUID = Settings.Get<ItemAlternateMeshGroups>().GetGroupByGUID(partForIndex.AlternateMeshGroup);
			if (groupByGUID == null || groupByGUID.AlternateMeshes == null)
			{
				return requirement.AllowIfNoAlternateMesh;
			}
			for (int i = 0; i < groupByGUID.AlternateMeshes.Length; i++)
			{
				if (groupByGUID.AlternateMeshes[i].MeshGUID == child.AssetMesh)
				{
					return (float)i == requirement.Value;
				}
			}
		}
		return requirement.AllowIfNoAlternateMesh;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Item uses alternate mesh " + requirement.Value + " at index " + requirement.MeshIndex;
	}
}
