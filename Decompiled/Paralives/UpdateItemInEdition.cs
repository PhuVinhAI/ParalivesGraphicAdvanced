using System.Collections.Generic;
using UnityEngine;

public class UpdateItemInEdition : ParaSystemBase
{
	public override void Update()
	{
		if (ItemManager.Instance.ItemInEditionRoot == null)
		{
			return;
		}
		ItemObjectRoot itemInEditionRoot = ItemManager.Instance.ItemInEditionRoot;
		ItemCubeTransform cubeTransform = itemInEditionRoot.CubeTransform;
		float y = 0f;
		if (itemInEditionRoot.IsCeilingItem)
		{
			y = 2.5f;
		}
		else if (itemInEditionRoot.IsWallItem)
		{
			y = ((!itemInEditionRoot.SnapsToBottomOfWall) ? 2f : (cubeTransform.FinalSize.y / 2f));
		}
		cubeTransform.LocalPosition = new Vector3(5f, y, 5f);
		if (itemInEditionRoot.IsResizable)
		{
			itemInEditionRoot.MinSizes.x = Mathf.Max(0f, itemInEditionRoot.MinSizes.x);
			itemInEditionRoot.MinSizes.y = Mathf.Max(0f, itemInEditionRoot.MinSizes.y);
			itemInEditionRoot.MinSizes.z = Mathf.Max(0f, itemInEditionRoot.MinSizes.z);
			itemInEditionRoot.MinSizes.x = (itemInEditionRoot.ResizableAxes.x ? Mathf.Min(itemInEditionRoot.MinSizes.x, cubeTransform.Size.x) : cubeTransform.Size.x);
			itemInEditionRoot.MaxSizes.x = ((itemInEditionRoot.ResizableAxes.x && itemInEditionRoot.HasMaxSize) ? Mathf.Max(itemInEditionRoot.MaxSizes.x, cubeTransform.Size.x) : cubeTransform.Size.x);
			itemInEditionRoot.MinSizes.y = (itemInEditionRoot.ResizableAxes.y ? Mathf.Min(itemInEditionRoot.MinSizes.y, cubeTransform.Size.y) : cubeTransform.Size.y);
			itemInEditionRoot.MaxSizes.y = ((itemInEditionRoot.ResizableAxes.y && itemInEditionRoot.HasMaxSize) ? Mathf.Max(itemInEditionRoot.MaxSizes.y, cubeTransform.Size.y) : cubeTransform.Size.y);
			itemInEditionRoot.MinSizes.z = (itemInEditionRoot.ResizableAxes.z ? Mathf.Min(itemInEditionRoot.MinSizes.z, cubeTransform.Size.z) : cubeTransform.Size.z);
			itemInEditionRoot.MaxSizes.z = ((itemInEditionRoot.ResizableAxes.z && itemInEditionRoot.HasMaxSize) ? Mathf.Max(itemInEditionRoot.MaxSizes.z, cubeTransform.Size.z) : cubeTransform.Size.z);
		}
		if (itemInEditionRoot.IsScalable)
		{
			itemInEditionRoot.MinScale = Mathf.Max(0f, itemInEditionRoot.MinScale);
		}
		ItemObjectFitToRoomHeight[] componentsInChildren = itemInEditionRoot.GetComponentsInChildren<ItemObjectFitToRoomHeight>();
		foreach (ItemObjectFitToRoomHeight item in componentsInChildren)
		{
			ItemManager.Instance.DirtyFitToRooms.Add(item);
		}
		itemInEditionRoot.ClearCachedLists();
		List<ulong> list = new List<ulong>();
		ItemMeshReference[] componentsInChildren2 = itemInEditionRoot.GetComponentsInChildren<ItemMeshReference>(includeInactive: true);
		foreach (ItemMeshReference itemMeshReference in componentsInChildren2)
		{
			int num = list.IndexOf(itemMeshReference.AssetMesh);
			if (num == -1)
			{
				num = list.Count;
				list.Add(itemMeshReference.AssetMesh);
			}
			itemMeshReference.MeshIndex = num;
			if (!itemMeshReference.Item.IsRepeated())
			{
				itemInEditionRoot.SetMesh(itemMeshReference.Item.GUID, itemMeshReference.AssetMesh, itemMeshReference.DefaultPadding);
			}
			itemMeshReference.SetShadowCastingMode();
			ItemManager.Instance.DirtyMeshes.AddUnique(itemMeshReference);
			if (itemMeshReference.GetComponent<ItemObjectMirror>() == null && itemMeshReference.GetComponent<ItemObjectPicture>() == null && itemMeshReference.GetComponent<ItemCutoutObject>() == null)
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(itemMeshReference);
			}
		}
		ItemCubeTransform[] componentsInChildren3 = itemInEditionRoot.GetComponentsInChildren<ItemCubeTransform>(includeInactive: true);
		foreach (ItemCubeTransform item2 in componentsInChildren3)
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(item2);
			ItemManager.Instance.DirtySizes.AddUnique(item2);
		}
		ItemObjectText[] componentsInChildren4 = itemInEditionRoot.GetComponentsInChildren<ItemObjectText>(includeInactive: true);
		foreach (ItemObjectText itemObjectText in componentsInChildren4)
		{
			if (!itemObjectText.Item.IsRepeated())
			{
				itemInEditionRoot.SetText(itemObjectText.Item.GUID, itemObjectText.Text);
			}
			ItemManager.Instance.DirtyTexts.AddUnique(itemObjectText);
		}
		ItemObjectPicture[] componentsInChildren5 = itemInEditionRoot.GetComponentsInChildren<ItemObjectPicture>(includeInactive: true);
		foreach (ItemObjectPicture itemObjectPicture in componentsInChildren5)
		{
			itemInEditionRoot.SetPicture(itemObjectPicture.Item.GUID, itemObjectPicture.AssetPicture, itemObjectPicture.IsFitted);
			ItemManager.Instance.DirtyPictures.AddUnique(itemObjectPicture);
		}
		LerpBasedOnState[] componentsInChildren6 = itemInEditionRoot.GetComponentsInChildren<LerpBasedOnState>(includeInactive: true);
		for (int i = 0; i < componentsInChildren6.Length; i++)
		{
			foreach (LerpStateRule itemStateRule in componentsInChildren6[i].ItemStateRules)
			{
				foreach (LerpStateSubRule itemSubRule in itemStateRule.ItemSubRules)
				{
					ItemCubeTransform component = itemStateRule.GetTargetObject(itemInEditionRoot, itemSubRule.TargetObject).GetComponent<ItemCubeTransform>();
					if (!itemSubRule.InLerpingAndState)
					{
						itemSubRule.DefaultTransform = itemSubRule.GetTransformType(component);
					}
				}
			}
		}
		foreach (ItemStateValue defaultStateValue in itemInEditionRoot.DefaultStateValues)
		{
			if (itemInEditionRoot.StateValues.ContainsKey(defaultStateValue.State))
			{
				if (itemInEditionRoot.StateValues[defaultStateValue.State] != defaultStateValue.DefaultValue)
				{
					ItemManager.Instance.DirtyStates.AddUnique((itemInEditionRoot, defaultStateValue.State, ItemStateEvent.OnExit, itemInEditionRoot.StateValues[defaultStateValue.State], false, true));
					itemInEditionRoot.StateValues[defaultStateValue.State] = defaultStateValue.DefaultValue;
					ItemManager.Instance.DirtyStates.AddUnique((itemInEditionRoot, defaultStateValue.State, ItemStateEvent.OnEnter, itemInEditionRoot.StateValues[defaultStateValue.State], false, true));
				}
			}
			else
			{
				itemInEditionRoot.StateValues.Add(defaultStateValue.State, defaultStateValue.DefaultValue);
				ItemManager.Instance.DirtyStates.AddUnique((itemInEditionRoot, defaultStateValue.State, ItemStateEvent.OnEnter, itemInEditionRoot.StateValues[defaultStateValue.State], false, true));
			}
		}
		ItemObjectLight[] componentsInChildren7 = itemInEditionRoot.GetComponentsInChildren<ItemObjectLight>(includeInactive: true);
		for (int i = 0; i < componentsInChildren7.Length; i++)
		{
			componentsInChildren7[i].Refresh();
		}
	}
}
