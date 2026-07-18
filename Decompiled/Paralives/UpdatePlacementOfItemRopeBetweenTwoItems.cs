using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdatePlacementOfItemRopeBetweenTwoItems : ParaSystemBase
{
	public override void Update()
	{
		if (GameLoadingManager.State != State.Game || PlayerManager.Instance.Players[0].State == GameStates.PrefabEditor)
		{
			return;
		}
		foreach (ItemObjectRopeBetweenTwoItems ropeBetweenTwoItem in ItemManager.Instance.RopeBetweenTwoItems)
		{
			ItemObjectRoot root = ropeBetweenTwoItem.Item.Root;
			ItemObjectRoot itemObjectRoot;
			if (!(ropeBetweenTwoItem.CachedItemA == null))
			{
				itemObjectRoot = ropeBetweenTwoItem.CachedItemA;
			}
			else
			{
				ItemObjectRoot itemObjectRoot2 = (ropeBetweenTwoItem.CachedItemA = ItemManager.Instance.GetItemByInstanceID(root.ItemRopeAInstanceID));
				itemObjectRoot = itemObjectRoot2;
			}
			ItemObjectRoot itemObjectRoot3 = itemObjectRoot;
			ItemObjectRoot itemObjectRoot4;
			if (!(ropeBetweenTwoItem.CachedItemB == null))
			{
				itemObjectRoot4 = ropeBetweenTwoItem.CachedItemB;
			}
			else
			{
				ItemObjectRoot itemObjectRoot2 = (ropeBetweenTwoItem.CachedItemB = ItemManager.Instance.GetItemByInstanceID(root.ItemRopeBInstanceID));
				itemObjectRoot4 = itemObjectRoot2;
			}
			ItemObjectRoot itemObjectRoot5 = itemObjectRoot4;
			if (itemObjectRoot3 == null || itemObjectRoot5 == null || itemObjectRoot3.gameObject == null || itemObjectRoot5.gameObject == null)
			{
				bool flag = itemObjectRoot3 == null || itemObjectRoot3.gameObject == null;
				bool flag2 = itemObjectRoot5 == null || itemObjectRoot5.gameObject == null;
				Debug.Log("Destroying " + root.name + " because " + (flag ? root.ItemRopeAInstanceID.ToString() : "") + (flag2 ? root.ItemRopeBInstanceID.ToString() : ""));
				ItemManager.Instance.DestroyItem(root);
				break;
			}
			bool flag3 = itemObjectRoot3.gameObject.activeInHierarchy && itemObjectRoot5.gameObject.activeInHierarchy;
			root.gameObject.SetActive(flag3);
			if (!flag3 || (!(itemObjectRoot3.CubeTransform.LocalPosition != ropeBetweenTwoItem.LastItemAPosition) && !(itemObjectRoot5.CubeTransform.LocalPosition != ropeBetweenTwoItem.LastItemBPosition) && !(itemObjectRoot3.transform.rotation != ropeBetweenTwoItem.LastItemARotation) && !(itemObjectRoot5.transform.rotation != ropeBetweenTwoItem.LastItemBRotation)))
			{
				continue;
			}
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemObjectRoot3.CatalogueGUID);
			CatalogueItemRope itemRopeData = null;
			if (itemByGUID.RopeItems != null)
			{
				CatalogueItemRope[] ropeItems = itemByGUID.RopeItems;
				foreach (CatalogueItemRope catalogueItemRope in ropeItems)
				{
					if (catalogueItemRope.GUID == root.ItemRopeGUID)
					{
						itemRopeData = catalogueItemRope;
					}
				}
			}
			Vector3 vector = GetRopeAnchorPositionOnItem(itemObjectRoot3);
			Vector3 vector2 = GetRopeAnchorPositionOnItem(itemObjectRoot5) - vector;
			root.CubeTransform.LocalPosition = vector + vector2 * 0.5f;
			Quaternion rotation = Quaternion.LookRotation(vector2, Vector3.up);
			root.transform.rotation = rotation;
			root.transform.Rotate(Vector3.up, 90f, Space.Self);
			root.CubeTransform.Size = new Vector3(vector2.magnitude, root.CubeTransform.Size.y, root.CubeTransform.Size.z);
			foreach (ItemCubeTransform child in root.GetChildren<ItemCubeTransform>())
			{
				ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
				ItemManager.Instance.DirtySizes.AddUnique(child);
			}
			ropeBetweenTwoItem.LastItemAPosition = itemObjectRoot3.CubeTransform.LocalPosition;
			ropeBetweenTwoItem.LastItemBPosition = itemObjectRoot5.CubeTransform.LocalPosition;
			ropeBetweenTwoItem.LastItemARotation = itemObjectRoot3.transform.rotation;
			ropeBetweenTwoItem.LastItemBRotation = itemObjectRoot5.transform.rotation;
			Vector3 GetRopeAnchorPositionOnItem(ItemObjectRoot itemObjectRoot6)
			{
				if (itemRopeData != null)
				{
					List<LocatorData> itemLocatorsByTag = ItemLocatorManager.Instance.GetItemLocatorsByTag(itemObjectRoot6.InstanceID, itemRopeData.ItemLocator, 0f, 0uL, 0uL);
					if (itemLocatorsByTag != null && itemLocatorsByTag.Count > 0)
					{
						return itemLocatorsByTag[0].Position;
					}
				}
				return itemObjectRoot6.CubeTransform.LocalPosition;
			}
		}
	}
}
