using System.Collections.Generic;
using Setting;

public class ItemsSetter : SetterBase
{
	public ItemsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Items>();
		Type = typeof(Items);
	}

	public CatalogueItemSetter AllItems_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItems", typeof(CatalogueItem[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItems", typeof(CatalogueItem), index, guid));
		return new CatalogueItemSetter
		{
			Setter = this
		};
	}

	public void AllItems_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItems", typeof(CatalogueItem[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllItems_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItems", typeof(CatalogueItem[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultPrefabPath(string defaultPrefabPath)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultPrefabPath", typeof(string), -1, 0uL));
		SetFieldValue(defaultPrefabPath);
	}

	public void SetModPrefabPath(string modPrefabPath)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ModPrefabPath", typeof(string), -1, 0uL));
		SetFieldValue(modPrefabPath);
	}

	public void SetDefaultModEditorSavedGame(ulong defaultModEditorSavedGame)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultModEditorSavedGame", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultModEditorSavedGame);
	}

	public void SetItemAddedToInventoryNotification(ulong itemAddedToInventoryNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemAddedToInventoryNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(itemAddedToInventoryNotification);
	}

	public void SetItemPurchaseNotification(ulong itemPurchaseNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemPurchaseNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(itemPurchaseNotification);
	}

	public void SetFoodItemPurchaseNotification(ulong foodItemPurchaseNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FoodItemPurchaseNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(foodItemPurchaseNotification);
	}

	public void SetAbsoluteMinimumScale(float absoluteMinimumScale)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AbsoluteMinimumScale", typeof(float), -1, 0uL));
		SetFieldValue(absoluteMinimumScale);
	}

	public void SetLotMovingObject(ulong lotMovingObject)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LotMovingObject", typeof(ulong), -1, 0uL));
		SetFieldValue(lotMovingObject);
	}

	public void SetSingleFoodGenericItem(ulong singleFoodGenericItem)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SingleFoodGenericItem", typeof(ulong), -1, 0uL));
		SetFieldValue(singleFoodGenericItem);
	}

	public void SetGroupFoodGenericItem(ulong groupFoodGenericItem)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GroupFoodGenericItem", typeof(ulong), -1, 0uL));
		SetFieldValue(groupFoodGenericItem);
	}

	public void SetRestaurantFoodItem(ulong restaurantFoodItem)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RestaurantFoodItem", typeof(ulong), -1, 0uL));
		SetFieldValue(restaurantFoodItem);
	}

	public ItemsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
