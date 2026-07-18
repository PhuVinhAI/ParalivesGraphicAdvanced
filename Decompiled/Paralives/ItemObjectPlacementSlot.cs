using System.Collections.Generic;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class ItemObjectPlacementSlot : ItemObjectComponent
{
	[AutoGUID]
	public ulong GUID;

	[SettingItemReference(typeof(ItemPlacementSlots), "Tags", true)]
	public ulong Tag;

	[Tooltip("If left empty any item can be placed in the slot, if not, only the added tag can be placed in the slot")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public List<UlongAndGuid> ValidItemTags = new List<UlongAndGuid>();

	[Tooltip("Offset for the boxcast when checking for any item on the Placement Slot")]
	public Vector3 BoxCastOffset;

	public bool PlacementSlotForAnimation;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong ChangesPivotBasedOnSkinProperty;

	public int ItemOnInstanceID { get; set; } = -1;

	public ItemObjectChairSlot ChairSlotLinked { get; set; }

	public ulong RepeaterGUID { get; set; }

	private void Start()
	{
		if (base.isActiveAndEnabled)
		{
			base.Item.Root.ItemPlacementSlots[GUID] = this;
			base.CubeTransform = GetComponent<ItemCubeTransform>();
			ItemObjectChairSlot componentInChildren = GetComponentInChildren<ItemObjectChairSlot>();
			if (componentInChildren != null)
			{
				ChairSlotLinked = componentInChildren;
			}
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectPlacementSlot:");
		if (GUID != 0L)
		{
			yaml.AppendLine(" GUID:" + GUID);
		}
		if (Tag != 0L)
		{
			yaml.AppendLine(" Tag:" + Tag);
		}
		AppendPrimitiveList(yaml, ValidItemTags, "ValidTags:", "ValidTag:", 1);
		if (BoxCastOffset != default(Vector3))
		{
			Vector3 boxCastOffset = BoxCastOffset;
			yaml.AppendLine(" BoxCastOffset:" + boxCastOffset.ToString());
		}
		if (PlacementSlotForAnimation)
		{
			yaml.AppendLine(" PlacementSlotForAnimation:" + PlacementSlotForAnimation);
		}
		if (ChangesPivotBasedOnSkinProperty != 0L)
		{
			yaml.AppendLine(" ChangesPivotBasedOnSkinProperty:" + ChangesPivotBasedOnSkinProperty);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " GUID")
			{
				Put(ref GUID);
			}
			if (text == " Tag")
			{
				Put(ref Tag);
			}
			if (text == " ValidTags")
			{
				PutPrimitiveList(lines, ValidItemTags, ref i, "  ValidTag");
			}
			if (text == " BoxCastOffset")
			{
				Put(ref BoxCastOffset);
			}
			if (text == " PlacementSlotForAnimation")
			{
				Put(ref PlacementSlotForAnimation);
			}
			if (text == " ChangesPivotBasedOnSkinProperty")
			{
				Put(ref ChangesPivotBasedOnSkinProperty);
			}
		}
	}

	public void SetItemToSlot(ItemObjectRoot item)
	{
		item.PlacementSlotPlacedOn = GUID;
		ItemOnInstanceID = item.InstanceID;
		UpdateItemTransformOnSlot(item);
	}

	public void UpdateItemTransformOnSlot(ItemObjectRoot item)
	{
		item.transform.localPosition = (item.CubeTransform.LocalPosition = base.transform.position);
		item.CubeTransform.LocalRotation = base.transform.eulerAngles;
		item.transform.rotation = base.transform.rotation;
		if (ChangesPivotBasedOnSkinProperty != 0L && item.CurrentSkinGUID != 0L)
		{
			float num = 0f;
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(item.CurrentSkinGUID);
			if (skinByGUID != null)
			{
				SkinProperty property = skinByGUID.GetProperty(ChangesPivotBasedOnSkinProperty);
				if (property != null)
				{
					num = property.SizeXY.y;
				}
			}
			item.transform.localPosition = (item.CubeTransform.LocalPosition = base.transform.position + base.transform.up * num * 0.5f);
		}
		ItemManager.Instance.DirtyCubeTransforms.Add(item.CubeTransform);
	}

	public List<ItemObjectRoot> BoxCastOnPlacementSlot(List<ItemObjectRoot> itemsToIgnore = null)
	{
		(List<float3> points, List<float3> normals, List<ColliderType> colliders, List<GameObject> gameObjects) tuple = RaycastSystem.BoxCastAll(base.transform.position + base.transform.rotation * BoxCastOffset, base.transform.up / 2f, base.CubeTransform.FinalSize / 2f, base.transform.rotation, 0.1f, includeTerrain: false, includeFloor: false, includeWalls: false);
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (GameObject item in tuple.gameObjects)
		{
			if (!(item == base.gameObject) && !(item == base.Item.Root.gameObject) && item.TryGetComponent<ItemObject>(out var component))
			{
				ItemObjectRoot root = component.Root;
				if (!list.Contains(root) && (itemsToIgnore == null || !itemsToIgnore.Contains(root)))
				{
					list.Add(root);
				}
			}
		}
		return list;
	}

	public bool CompareValidTags(UlongAndGuid[] tags)
	{
		if (tags == null)
		{
			return false;
		}
		if (ValidItemTags == null || ValidItemTags.Count == 0)
		{
			return true;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		foreach (UlongAndGuid validItemTag in ValidItemTags)
		{
			if (buildModeCatalogTags.CompareTagToTags(validItemTag, tags))
			{
				return true;
			}
		}
		return false;
	}
}
